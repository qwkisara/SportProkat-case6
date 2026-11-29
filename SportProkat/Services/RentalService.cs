using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace SportProkat.Services;

public class RentalService
{
    private readonly SportProkat.Data.Database db;
    private readonly SportProkat.Models.UserSession session;

    public RentalService(SportProkat.Data.Database db, SportProkat.Models.UserSession session)
    {
        this.db = db;
        this.session = session;
    }

    private void StaffOnly()
    {
        if (session.Role != "Сотрудник пункта проката" && session.Role != "Администратор")
            throw new Exception("Операция доступна сотруднику");
    }

    private long Save(string sql, params MySqlParameter[] parameters)
    {
        db.CheckSession();
        using (var connection = new MySqlConnection(session.ConnectionString))
        {
            connection.Open();
            using (var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    using (var command = new MySqlCommand(sql, connection, transaction))
                    {
                        command.Parameters.AddRange(parameters);
                        if (command.ExecuteNonQuery() == 0)
                            throw new Exception("Запись недоступна или уже изменена");
                        long id = command.LastInsertedId;
                        transaction.Commit();
                        return id;
                    }
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }

    public long CreateRental(int clientId, int equipmentId, DateTime start, DateTime end)
    {
        string table;
        if (session.Role == "Клиент")
        {
            if (clientId != session.UserId)
                throw new Exception("Можно оформить только свою аренду");
            table = "my_rentals";
        }
        else
        {
            StaffOnly();
            table = "rentals";
        }
        if (start < DateTime.Now.AddMinutes(-1))
            throw new Exception("Начало аренды не может быть в прошлом");
        if (end <= start)
            throw new Exception("Окончание должно быть позже начала");
        var busy = db.Read("SELECT equipment_id FROM equipment_busy WHERE equipment_id=@id AND ((starts_at<@end AND ends_at>@start) OR (status='Выдана' AND ends_at<=CURRENT_TIMESTAMP)) LIMIT 1",
            new MySqlParameter("@id", equipmentId), new MySqlParameter("@start", start), new MySqlParameter("@end", end));
        if (busy.Rows.Count > 0)
            throw new Exception("Инвентарь занят на выбранный период.");
        var equipment = db.Read(
    "SELECT hourly_rate FROM equipment WHERE equipment_id=@id",
    new MySqlParameter("@id", equipmentId));

        if (equipment.Rows.Count == 0)
            throw new Exception("Инвентарь не найден");

        decimal rate = Convert.ToDecimal(equipment.Rows[0]["hourly_rate"]);

        return Save(
            "INSERT INTO " + table +
            " (user_id,equipment_id,starts_at,ends_at,hourly_rate)" +
            " VALUES(@user,@equipment,@start,@end,@rate)",
            new MySqlParameter("@user", clientId),
            new MySqlParameter("@equipment", equipmentId),
            new MySqlParameter("@start", start),
            new MySqlParameter("@end", end),
            new MySqlParameter("@rate", rate));
    }

    public void CancelRental(int rentalId)
    {
        string table = "rentals";
        if (session.Role == "Клиент")
            table = "my_rentals";
        else
            StaffOnly();
        Save("UPDATE " + table + " SET status='Отменена' WHERE rental_id=@id AND status IN ('Ожидает предоплаты','Забронирована')",
            new MySqlParameter("@id", rentalId));
    }

    public void CreateContract(int rentalId)
    {
        StaffOnly();
        Save("INSERT INTO rental_contracts (rental_id) VALUES(@id)", new MySqlParameter("@id", rentalId));
    }

    public void SignContract(int rentalId)
    {
        StaffOnly();
        Save("UPDATE rental_contracts SET signed_at=CURRENT_TIMESTAMP WHERE rental_id=@id AND signed_at IS NULL",
            new MySqlParameter("@id", rentalId));
    }

    public long RequestPayment(int rentalId, string type, string requestKey)
    {
        if (session.Role != "Клиент")
            StaffOnly();
        if (string.IsNullOrWhiteSpace(requestKey))
            throw new Exception("Не задан ключ запроса");
        string table = session.Role == "Клиент" ? "my_payments" : "payments";
        using (var connection = new MySqlConnection(session.ConnectionString))
        {
            connection.Open();
            var command = new MySqlCommand("SELECT payment_id,rental_id,payment_type FROM " + table + " WHERE request_key=@key", connection);
            command.Parameters.AddWithValue("@key", requestKey);
            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    if (reader.GetInt32("rental_id") != rentalId || reader.GetString("payment_type") != type)
                        throw new Exception("Ключ относится к другому платежу");
                    return reader.GetInt32("payment_id");
                }
            }
        }
        return Save("INSERT INTO payments (rental_id,payment_type,amount,request_key) VALUES(@rental,@type,0,@key)",
            new MySqlParameter("@rental", rentalId), new MySqlParameter("@type", type),
            new MySqlParameter("@key", requestKey));
    }

    public void ConfirmTestPayment(int paymentId, bool success)
    {
        StaffOnly();
        Save("UPDATE payments SET status=@status WHERE payment_id=@id AND status='Ожидает'",
            new MySqlParameter("@status", success ? "Оплачен" : "Отклонён"), new MySqlParameter("@id", paymentId));
    }

    public void IssueRental(int rentalId)
    {
        StaffOnly();
        Save("UPDATE rentals SET status='Выдана' WHERE rental_id=@id AND status IN ('Ожидает предоплаты','Забронирована')",
            new MySqlParameter("@id", rentalId));
    }

    public void ReturnRental(int rentalId, bool damaged, string description)
    {
        StaffOnly();
        if (damaged && string.IsNullOrWhiteSpace(description))
            throw new Exception("Опишите повреждение");
        Save("UPDATE rentals SET return_condition=@condition,damage_description=@description,status='Закрыта' WHERE rental_id=@id AND status='Выдана'",
            new MySqlParameter("@condition", damaged ? "Повреждён" : "Исправен"),
            new MySqlParameter("@description", damaged ? (object)description : DBNull.Value),
            new MySqlParameter("@id", rentalId));
    }

    public void AssignMaster(int repairId, int userId)
    {
        StaffOnly();
        Save("UPDATE repairs SET user_id=@user WHERE repair_id=@id AND status='Требует ремонта'",
            new MySqlParameter("@user", userId), new MySqlParameter("@id", repairId));
    }

    public void RepairStep(int repairId, string status, string diagnosis, string result)
    {
        if (session.Role != "Мастер по ремонту" && session.Role != "Администратор")
            throw new Exception("Операция доступна мастеру");
        string table = session.Role == "Мастер по ремонту" ? "my_repairs" : "repairs";
        Save("UPDATE " + table + " SET diagnosis=COALESCE(@diagnosis,diagnosis),result=COALESCE(@result,result),status=@status WHERE repair_id=@id",
            new MySqlParameter("@diagnosis", (object)diagnosis ?? DBNull.Value),
            new MySqlParameter("@result", (object)result ?? DBNull.Value),
            new MySqlParameter("@status", status), new MySqlParameter("@id", repairId));
    }

    public void WriteOff(int equipmentId, string reason)
    {
        StaffOnly();
        if (string.IsNullOrWhiteSpace(reason))
            throw new Exception("Укажите причину списания");
        Save("UPDATE equipment SET writeoff_date=CURRENT_DATE,writeoff_reason=@reason,technical_condition='Списан' WHERE equipment_id=@id AND technical_condition='Не подлежит ремонту'",
            new MySqlParameter("@reason", reason), new MySqlParameter("@id", equipmentId));
    }
}
