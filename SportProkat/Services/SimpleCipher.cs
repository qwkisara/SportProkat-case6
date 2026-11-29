using System.Data;
using System.Text;

namespace SportProkat.Services;

// Простейший шифр
public static class SimpleCipher
{
    private const string Prefix = "SPC1:";
    private const string PhonePrefix = "SPT1:";
    private const int Shift = 7;

    public static string Encrypt(string value)
    {
        if (string.IsNullOrEmpty(value)) return value;
        byte[] bytes = Encoding.UTF8.GetBytes(value);
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] = unchecked((byte)(bytes[i] + Shift));
        return Prefix + Convert.ToBase64String(bytes);
    }

    public static string Decrypt(string value)
    {
        if (string.IsNullOrEmpty(value) || !value.StartsWith(Prefix, StringComparison.Ordinal))
            return value;
        try
        {
            byte[] bytes = Convert.FromBase64String(value[Prefix.Length..]);
            for (int i = 0; i < bytes.Length; i++)
                bytes[i] = unchecked((byte)(bytes[i] - Shift));
            return new UTF8Encoding(false, true).GetString(bytes);
        }
        catch (Exception ex) when (ex is FormatException or DecoderFallbackException)
        {
            throw new InvalidOperationException("Не удалось расшифровать электронную почту. Проверьте сохранённые данные.", ex);
        }
    }

    public static DataTable DecryptEmails(DataTable table)
    {
        if (table.Columns.Contains("email"))
            foreach (DataRow row in table.Rows)
                if (!row.IsNull("email"))
                    row["email"] = Decrypt(row["email"].ToString()!);
        return table;
    }

    public static string EncryptPhone(string phone) =>
        string.IsNullOrEmpty(phone) ? phone : PhonePrefix + ShiftPhoneDigits(phone, Shift);

    public static string DecryptPhone(string phone) =>
        phone.StartsWith(PhonePrefix, StringComparison.Ordinal)
            ? ShiftPhoneDigits(phone[PhonePrefix.Length..], 10 - Shift)
            : phone;

    private static string ShiftPhoneDigits(string phone, int shift)
    {
        char[] characters = phone.ToCharArray();
        for (int i = 0; i < characters.Length; i++)
            if (characters[i] is >= '0' and <= '9')
                characters[i] = (char)('0' + (characters[i] - '0' + shift) % 10);
        return new string(characters);
    }

    public static DataTable DecryptContacts(DataTable table)
    {
        DecryptEmails(table);
        if (table.Columns.Contains("phone"))
            foreach (DataRow row in table.Rows)
                if (!row.IsNull("phone"))
                    row["phone"] = DecryptPhone(row.Field<string>("phone")!);
        return table;
    }
}
