using System.Data;
using SportProkat.Services;
using SportProkat.Models;
using static SportProkat.Data.Database;

namespace SportProkat.Data;

public class Repository
{
    private readonly Database db;
    private readonly UserSession user;

    public Repository(Database db, UserSession user)
    {
        this.db = db;
        this.user = user;
    }

    public DataTable Equipment() => db.Read("SELECT e.equipment_id,e.category_id,e.inventory_number,e.equipment_name,c.category_name,e.technical_condition,e.hourly_rate FROM equipment e JOIN categories c ON c.category_id=e.category_id ORDER BY e.equipment_id");
    public DataTable Categories() => db.Read("SELECT category_id,category_name FROM categories ORDER BY category_name");
    public DataTable AvailableEquipment() => db.Read("SELECT equipment_id,equipment_name,hourly_rate,CONCAT(equipment_name,' / ',inventory_number) AS equipment_label FROM equipment WHERE technical_condition='Исправен' ORDER BY equipment_name,inventory_number");
    public DataTable Clients() => db.Read($"SELECT u.user_id,CONCAT_WS(' / ', {FullName("u")}, NULLIF(u.phone, '')) AS name FROM public_users u WHERE u.role='Клиент' AND u.is_active=1 ORDER BY u.last_name");
    public DataTable Masters() => db.Read($"SELECT u.user_id,{FullName("u")} AS name FROM public_users u WHERE u.role='Мастер по ремонту' AND u.is_active=1 ORDER BY u.last_name");
    public DataTable Profile() => SimpleCipher.DecryptEmails(db.Read("SELECT * FROM my_profile"));
    public void SaveProfile(string phone, string email) => db.Execute("UPDATE my_profile SET phone=@phone,email=@email", P("@phone", phone), P("@email", SimpleCipher.Encrypt(email)));
    private string Source(string kind)
    {
        if (kind == "Ремонты")
        {
            if (!user.IsStaff && !user.IsMaster)
                throw new Exception("Недостаточно прав.");
            return user.Role == "Мастер по ремонту" ? "my_repairs" : "repairs";
        }
        if (!user.IsClient && !user.IsStaff)
            throw new Exception("Недостаточно прав.");
        return kind switch
        {
            "Аренды" => user.IsClient ? "my_rentals" : "rentals",
            "Платежи" => user.IsClient ? "my_payments" : "payments",
            "Договоры" => user.IsClient ? "my_contracts" : "rental_contracts",
            "Чеки" => user.IsClient ? "my_receipts" : "receipts",
            _ => throw new Exception("Неизвестный раздел.")
        };
    }
    private const string RentalCost = "ROUND(CEILING(TIMESTAMPDIFF(SECOND,r.starts_at,r.ends_at)/3600)*r.hourly_rate,2)";
    private string RentalSelect() => "SELECT r.*, " + RentalCost + " AS total_amount FROM " + Source("Аренды") + " r";
    private static string FullName(string alias) =>
        $"NULLIF(CONCAT_WS(' ', {alias}.last_name, {alias}.first_name, NULLIF({alias}.patronymic, '')), '')";

    // Keep the same role-scoped sources used by the existing document preview.
    private string ClientSource => user.IsClient ? "my_profile" : "public_users";
    private string RentalDetailsJoin => $"""
         LEFT JOIN equipment e ON e.equipment_id = r.equipment_id
         LEFT JOIN {ClientSource} u ON u.user_id = r.user_id
        """;

    public DataTable Records(string kind)
    {
        string source = Source(kind);
        const string period = "r.starts_at AS rental_start, r.ends_at AS rental_end";
        string rentalDetails = $"{FullName("u")} AS client_name, e.equipment_name AS rental_equipment";
        return kind switch
        {
            "Аренды" => db.Read($"""
                SELECT r.rental_id, {rentalDetails}, {period}, r.status,
                       {RentalCost} AS total_amount, r.issued_at, r.returned_at,
                       r.return_condition, r.damage_description, r.hourly_rate, e.inventory_number,
                       r.rental_id AS rental_number
                       {(user.IsStaff ? $", {FullName("staff")} AS staff_name" : "")}
                FROM {source} r
                {RentalDetailsJoin}
                {(user.IsStaff ? "LEFT JOIN public_users staff ON staff.user_id = r.processed_by" : "")}
                """),
            "Платежи" => db.Read($"""
                SELECT p.payment_id, p.rental_id, {rentalDetails}, {period}, p.amount,
                       p.payment_type, p.status, p.paid_at, p.processed_at, e.inventory_number,
                       p.payment_id AS payment_number
                FROM {source} p
                LEFT JOIN {Source("Аренды")} r ON r.rental_id = p.rental_id
                {RentalDetailsJoin}
                """),
            "Договоры" => db.Read($"""
                SELECT d.rental_id, d.contract_number, {rentalDetails}, {period},
                       {RentalCost} AS total_amount, d.created_at, d.signed_at, e.inventory_number
                FROM {source} d
                LEFT JOIN {Source("Аренды")} r ON r.rental_id = d.rental_id
                {RentalDetailsJoin}
                """),
            "Чеки" => db.Read($"""
                SELECT d.receipt_id, d.payment_id, d.receipt_number, {rentalDetails}, {period},
                       p.amount, p.payment_type, p.paid_at, d.issued_at AS receipt_issued_at, e.inventory_number
                FROM {source} d
                LEFT JOIN {Source("Платежи")} p ON p.payment_id = d.payment_id
                LEFT JOIN {Source("Аренды")} r ON r.rental_id = p.rental_id
                {RentalDetailsJoin}
                """),
            "Ремонты" => db.Read($"""
                SELECT r.repair_id, e.equipment_name, e.inventory_number, {FullName("u")} AS master_name,
                       r.status, r.defect_description, r.reported_at, r.started_at, r.completed_at,
                       r.checked_at, r.diagnosis, r.result, r.repair_id AS repair_number
                FROM {source} r
                LEFT JOIN equipment e ON e.equipment_id = r.equipment_id
                LEFT JOIN {(user.IsStaff ? "public_users" : "my_profile")} u ON u.user_id = r.user_id
                """),
            _ => throw new Exception("Неизвестный раздел.")
        };
    }

    public DataTable PayableRentals() => db.Read($"""
        SELECT r.rental_id, CONCAT_WS(' / ', {FullName("u")}, e.equipment_name,
               e.inventory_number, CONCAT(DATE_FORMAT(r.starts_at, '%d.%m.%Y %H:%i'),
               ' – ', DATE_FORMAT(r.ends_at, '%d.%m.%Y %H:%i'))) AS rental_label
        FROM {Source("Аренды")} r
        {RentalDetailsJoin}
        WHERE r.status IN ('Ожидает предоплаты','Забронирована')
        ORDER BY r.starts_at, r.rental_id
        """);
    public DataRow Payment(int id) => db.Read("SELECT * FROM " + Source("Платежи") + " WHERE payment_id=@id", P("@id", id)).Rows[0];
    public DataRow Rental(int id) => db.Read(RentalSelect() + " WHERE r.rental_id=@id", P("@id", id)).Rows[0];
    public DataRow EquipmentItem(int id) => db.Read("SELECT equipment_name,inventory_number FROM equipment WHERE equipment_id=@id", P("@id", id)).Rows[0];
    public DataRow Client(int id) => user.IsClient ? Profile().Rows[0] : SimpleCipher.DecryptEmails(db.Read("SELECT * FROM public_users WHERE user_id=@id", P("@id", id))).Rows[0];
    public DataTable RepairEquipment() => db.Read("SELECT equipment_id,equipment_name,CONCAT(equipment_name,' / ',inventory_number) AS equipment_label FROM equipment WHERE technical_condition<>'Списан' ORDER BY equipment_name,inventory_number");
    public void NewRepair(int equipment, string defect)
    {
        if (!user.IsStaff)
            throw new Exception("Недостаточно прав.");
        if (string.IsNullOrWhiteSpace(defect))
            throw new Exception("Опишите неисправность.");
        db.Execute("INSERT INTO repairs(equipment_id,defect_description) VALUES(@equipment,@defect)", P("@equipment", equipment), P("@defect", defect));
    }
    public void SaveEquipment(int? id, int category, string number, string name, decimal rate)
    {
        if (!user.IsStaff)
            throw new Exception("Недостаточно прав.");
        if (string.IsNullOrWhiteSpace(number) || string.IsNullOrWhiteSpace(name) || rate <= 0)
            throw new Exception("Заполните сведения об инвентаре.");
        if (id == null)
            db.Execute("INSERT INTO equipment(category_id,inventory_number,equipment_name,hourly_rate,technical_condition) VALUES(@cat,@number,@name,@rate,'Исправен')", P("@cat", category), P("@number", number), P("@name", name), P("@rate", rate));
        else
            db.Execute("UPDATE equipment SET category_id=@cat,inventory_number=@number,equipment_name=@name,hourly_rate=@rate WHERE equipment_id=@id", P("@cat", category), P("@number", number), P("@name", name), P("@rate", rate), P("@id", id));
    }
    public void DeleteEquipment(int id)
    {
        if (!user.IsAdmin)
            throw new Exception("Удаление доступно администратору.");
        db.Execute("DELETE FROM equipment WHERE equipment_id=@id", P("@id", id));
    }
    private void AdminOnly()
    {
        if (!user.IsAdmin)
            throw new Exception("Доступ только администратору.");
    }
    public DataTable Users()
    {
        AdminOnly();
        return SimpleCipher.DecryptEmails(db.Read("SELECT user_id,login,last_name,first_name,patronymic,phone,email,role,is_active FROM users ORDER BY user_id"));
    }
    public DataTable Journal(DateTime from)
    {
        AdminOnly();
        return db.Read("SELECT log_id,login,event_type,logged_at FROM audit_log WHERE logged_at>=@from AND logged_at<@to ORDER BY logged_at DESC", P("@from", from), P("@to", from.AddDays(1)));
    }
    public DataTable Statistics()
    {
        AdminOnly();
        return db.Read("SELECT (SELECT COUNT(*) FROM users) AS users_count,(SELECT COUNT(*) FROM equipment) AS equipment_count,(SELECT COUNT(*) FROM rentals WHERE status IN ('Забронирована','Выдана','Ожидает предоплаты')) AS active_rentals,(SELECT COUNT(*) FROM repairs WHERE status NOT IN ('Завершён','Ремонт невозможен')) AS repairs_count,(SELECT COUNT(*) FROM audit_log WHERE event_type='Вход' AND logged_at>=CURRENT_DATE AND logged_at<CURRENT_DATE+INTERVAL 1 DAY) AS logins_today,(SELECT COALESCE(SUM(amount),0) FROM payments WHERE status='Оплачен' AND paid_at>=CURRENT_DATE AND paid_at<CURRENT_DATE+INTERVAL 1 DAY) AS paid_today");
    }
}
