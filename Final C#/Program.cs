using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
//Ya Allah!
namespace IsElanlariSistemi;

public class DuplicateUsernameException : Exception
{
    public DuplicateUsernameException(string message) : base(message) { }
}

public class InvalidInputException : Exception
{
    public InvalidInputException(string message) : base(message) { }
}

public class VacancyNotFoundException : Exception
{
    public VacancyNotFoundException(string message) : base(message) { }
}

public class CvNotFoundException : Exception
{
    public CvNotFoundException(string message) : base(message) { }
}

public class UserNotFoundException : Exception
{
    public UserNotFoundException(string message) : base(message) { }
}

public class InvalidPasswordException : Exception
{
    public InvalidPasswordException(string message) : base(message) { }
}

public enum UserType
{
    Worker,
    Employer
}

public class LanguageSkill
{
    public string Language { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;

    public override string ToString() => $"{Language} ({Level})";
}

public class CompanyExperience
{
    public string CompanyName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public override string ToString()
    {
        string end = EndDate.HasValue ? EndDate.Value.ToString("dd.MM.yyyy") : "hazirda";
        return $"{CompanyName} - {Position} ({StartDate:dd.MM.yyyy} - {end})";
    }
}

public class CV
{
    public int Id { get; set; }
    public string Specialty { get; set; } = string.Empty;
    public string School { get; set; } = string.Empty;
    public double UniversityEntryScore { get; set; }
    public List<string> Skills { get; set; } = new();
    public List<CompanyExperience> Companies { get; set; } = new();
    public DateTime? JobStartDate { get; set; }
    public DateTime? JobEndDate { get; set; }
    public List<LanguageSkill> Languages { get; set; } = new();
    public bool HasHonorsDiploma { get; set; }
    public string GithubLink { get; set; } = string.Empty;
    public string LinkedIn { get; set; } = string.Empty;

    public void Print()
    {
        Console.WriteLine($"  CV #{Id}");
        Console.WriteLine($"  Ixtisas: {Specialty}");
        Console.WriteLine($"  Mekteb: {School} (Qebul bali: {UniversityEntryScore})");
        Console.WriteLine($"  Bacariqlar: {(Skills.Count > 0 ? string.Join(", ", Skills) : "-")}");
        Console.WriteLine($"  Diller: {(Languages.Count > 0 ? string.Join(", ", Languages) : "-")}");
        Console.WriteLine($"  Ferqlenme Diplomu: {(HasHonorsDiploma ? "Var" : "Yoxdur")}");
        Console.WriteLine($"  GitHub: {(string.IsNullOrWhiteSpace(GithubLink) ? "-" : GithubLink)}");
        Console.WriteLine($"  LinkedIn: {(string.IsNullOrWhiteSpace(LinkedIn) ? "-" : LinkedIn)}");
        Console.WriteLine("  Is tecrubesi:");
        if (Companies.Count == 0)
        {
            Console.WriteLine("    - Yoxdur");
        }
        else
        {
            foreach (var c in Companies)
                Console.WriteLine($"    - {c}");
        }
    }
}

public abstract class Person
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int Age { get; set; }

    public override string ToString()
    {
        return $"[{Id}] {Name} {Surname} - {City}, {Age} yas, Tel: {Phone}";
    }
}

public class Worker : Person
{
    public List<CV> Cvs { get; set; } = new();
    public List<int> AppliedVacancyIds { get; set; } = new();
}

public class Employer : Person
{
    public List<Vacancy> Vacancies { get; set; } = new();
}

public class Vacancy
{
    public int Id { get; set; }
    public int EmployerId { get; set; }
    public string Position { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public List<string> RequiredSkills { get; set; } = new();
    public string City { get; set; } = string.Empty;
    public double? SalaryMin { get; set; }
    public double? SalaryMax { get; set; }
    public DateTime PostedDate { get; set; } = DateTime.Now;
    public bool IsActive { get; set; } = true;
    public List<int> AppliedWorkerIds { get; set; } = new();

    public override string ToString()
    {
        string salary = (SalaryMin.HasValue && SalaryMax.HasValue)
            ? $"{SalaryMin}-{SalaryMax} AZN"
            : "razilasma yolu ile";
        return $"[{Id}] {Position} | {Specialty} | {City} | Maas: {salary} | Bacariqlar: {string.Join(", ", RequiredSkills)} | {(IsActive ? "Aktiv" : "Baglidir")}";
    }
}

public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public UserType UserType { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
    public bool IsRead { get; set; } = false;
}

public class LogEntry
{
    public DateTime Date { get; set; } = DateTime.Now;
    public string Operation { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public static class LogService
{
    private static readonly string DataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
    private static readonly string LogPath = Path.Combine(DataFolder, "log.json");
    private static readonly JsonSerializerSettings Settings = new() { Formatting = Newtonsoft.Json.Formatting.Indented };
    private static readonly object LockObj = new();

    public static void Log(string operation, string detail, string status)
    {
        lock (LockObj)
        {
            try
            {
                if (!Directory.Exists(DataFolder))
                    Directory.CreateDirectory(DataFolder);

                List<LogEntry> logs;
                if (File.Exists(LogPath))
                {
                    string existingContent = File.ReadAllText(LogPath);
                    logs = string.IsNullOrWhiteSpace(existingContent)
                        ? new List<LogEntry>()
                        : (JsonConvert.DeserializeObject<List<LogEntry>>(existingContent, Settings) ?? new List<LogEntry>());
                }
                else
                {
                    logs = new List<LogEntry>();
                }

                logs.Add(new LogEntry
                {
                    Date = DateTime.Now,
                    Operation = operation,
                    Detail = detail,
                    Status = status
                });

                File.WriteAllText(LogPath, JsonConvert.SerializeObject(logs, Settings));
            }
            catch
            {

            }
        }
    }
}

public static class FileService
{
    private static readonly string DataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

    private static readonly JsonSerializerSettings Settings = new()
    {
        Formatting = Newtonsoft.Json.Formatting.Indented,
        Converters = { new StringEnumConverter() }
    };

    static FileService()
    {
        if (!Directory.Exists(DataFolder))
            Directory.CreateDirectory(DataFolder);
    }

    private static string GetPath(string fileName) => Path.Combine(DataFolder, fileName);

    public static void Save<T>(string fileName, T data)
    {
        try
        {
            string json = JsonConvert.SerializeObject(data, Settings);
            File.WriteAllText(GetPath(fileName), json);
        }
        catch (Exception ex)
        {
            LogService.Log("FileSave", $"{fileName} Faylina yazarken xeta: {ex.Message}", "Error");
            throw new IOException($"'{fileName}' Fayla yazmada xeta bash verdi.", ex);
        }
    }

    public static T Load<T>(string fileName) where T : new()
    {
        try
        {
            string path = GetPath(fileName);
            if (!File.Exists(path))
                return new T();

            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json))
                return new T();

            var result = JsonConvert.DeserializeObject<T>(json, Settings);
            return result ?? new T();
        }
        catch (Exception ex)
        {
            LogService.Log("FileLoad", $"{fileName} Faylini oxuyarken xeta: {ex.Message}", "Error");
            return new T();
        }
    }
}

public static class NotificationService
{
    private const string NotificationsFile = "Notifications.json";

    public static List<Notification> LoadAll() => FileService.Load<List<Notification>>(NotificationsFile);

    private static void SaveAll(List<Notification> list) => FileService.Save(NotificationsFile, list);

    public static void CreateNotification(int userId, UserType userType, string message)
    {
        try
        {
            var list = LoadAll();
            int newId = list.Count == 0 ? 1 : list.Max(n => n.Id) + 1;
            list.Add(new Notification
            {
                Id = newId,
                UserId = userId,
                UserType = userType,
                Message = message,
                Date = DateTime.Now,
                IsRead = false
            });
            SaveAll(list);
            LogService.Log("Bildiris", $"{userType} #{userId} ucun bildiris yaradildi: {message}", "Success");
        }
        catch (Exception ex)
        {
            LogService.Log("Bildiris", $"Bildiris yaradilarken xeta: {ex.Message}", "Error");
        }
    }

    public static List<Notification> GetUserNotifications(int userId, UserType userType)
    {
        return LoadAll()
            .Where(n => n.UserId == userId && n.UserType == userType)
            .OrderByDescending(n => n.Date)
            .ToList();
    }

    public static void MarkAllAsRead(int userId, UserType userType)
    {
        var list = LoadAll();
        bool changed = false;
        foreach (var n in list.Where(n => n.UserId == userId && n.UserType == userType && !n.IsRead))
        {
            n.IsRead = true;
            changed = true;
        }
        if (changed) SaveAll(list);
    }
}

public static class FilterService
{
    public static List<Vacancy> FilterVacancies(
        List<Vacancy> vacancies,
        string? city = null,
        string? specialty = null,
        string? skill = null,
        double? salaryMin = null)
    {
        var query = vacancies.Where(v => v.IsActive);

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(v => v.City.Contains(city, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(specialty))
            query = query.Where(v => v.Specialty.Contains(specialty, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(skill))
            query = query.Where(v => v.RequiredSkills.Any(s => s.Contains(skill, StringComparison.OrdinalIgnoreCase)));

        if (salaryMin.HasValue)
            query = query.Where(v => v.SalaryMax.HasValue && v.SalaryMax.Value >= salaryMin.Value);

        return query.ToList();
    }

    public static List<Worker> FilterWorkers(
        List<Worker> workers,
        string? city = null,
        string? skill = null,
        string? specialty = null)
    {
        var query = workers.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(w => w.City.Contains(city, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(skill))
            query = query.Where(w => w.Cvs.Any(cv => cv.Skills.Any(s => s.Contains(skill, StringComparison.OrdinalIgnoreCase))));

        if (!string.IsNullOrWhiteSpace(specialty))
            query = query.Where(w => w.Cvs.Any(cv => cv.Specialty.Contains(specialty, StringComparison.OrdinalIgnoreCase)));

        return query.ToList();
    }
}

public static class AuthService
{
    private const string WorkersFile = "workers.json";
    private const string EmployersFile = "employers.json";

    public static List<Worker> LoadWorkers() => FileService.Load<List<Worker>>(WorkersFile);
    public static List<Employer> LoadEmployers() => FileService.Load<List<Employer>>(EmployersFile);

    public static void SaveWorkers(List<Worker> workers) => FileService.Save(WorkersFile, workers);
    public static void SaveEmployers(List<Employer> employers) => FileService.Save(EmployersFile, employers);

    public static string HashPassword(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    private static void EnsureUniqueUsername(string username, List<Worker> workers, List<Employer> employers)
    {
        bool exists = workers.Any(w => w.Username.Equals(username, StringComparison.OrdinalIgnoreCase)) ||
                      employers.Any(e => e.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (exists)
            throw new DuplicateUsernameException($"'{username}' adli istifadeci adi artiq movcuddur.");
    }

    public static Worker RegisterWorker(string username, string password, string name, string surname,
        string city, string phone, int age)
    {
        var workers = LoadWorkers();
        var employers = LoadEmployers();

        EnsureUniqueUsername(username, workers, employers);

        int newId = workers.Count == 0 ? 1 : workers.Max(w => w.Id) + 1;

        var worker = new Worker
        {
            Id = newId,
            Username = username,
            PasswordHash = HashPassword(password),
            Name = name,
            Surname = surname,
            City = city,
            Phone = phone,
            Age = age
        };

        workers.Add(worker);
        SaveWorkers(workers);
        LogService.Log("Qeydiyyat", $"Worker qeydiyyatdan kecdi: {username}", "Ugurlu!");
        return worker;
    }

    public static Employer RegisterEmployer(string username, string password, string name, string surname,
        string city, string phone, int age)
    {
        var workers = LoadWorkers();
        var employers = LoadEmployers();

        EnsureUniqueUsername(username, workers, employers);

        int newId = employers.Count == 0 ? 1 : employers.Max(e => e.Id) + 1;

        var employer = new Employer
        {
            Id = newId,
            Username = username,
            PasswordHash = HashPassword(password),
            Name = name,
            Surname = surname,
            City = city,
            Phone = phone,
            Age = age
        };

        employers.Add(employer);
        SaveEmployers(employers);
        LogService.Log("Qeydiyyat", $"Employer qeydiyyatdan kecdi: {username}", "Ugurlu!");
        return employer;
    }

    public static (Person user, UserType type) Login(string username, string password)
    {
        string hash = HashPassword(password);

        var workers = LoadWorkers();
        var worker = workers.FirstOrDefault(w => w.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (worker != null)
        {
            if (worker.PasswordHash != hash)
            {
                LogService.Log("Login", $"Worker '{username}' ucun yanlis sifre cehdi", "Error");
                throw new InvalidPasswordException("Sifre yanlisdir.");
            }
            LogService.Log("Login", $"Worker daxil oldu: {username}", "Success");
            return (worker, UserType.Worker);
        }

        var employers = LoadEmployers();
        var employer = employers.FirstOrDefault(e => e.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (employer != null)
        {
            if (employer.PasswordHash != hash)
            {
                LogService.Log("Login", $"Employer '{username}' girishi ucun yanlis sifre!", "Error");
                throw new InvalidPasswordException("Sifre yanlisdir.");
            }
            LogService.Log("Login", $"Employer daxil oldu: {username}", "Success");
            return (employer, UserType.Employer);
        }

        LogService.Log("Login", $"Movcud olmayan istifadeci cehdi: {username}", "Error");
        throw new UserNotFoundException($"'{username}' bu adda istifadeci melumat bazasinda yoxdur!.");
    }
}

public static class VacancyService
{
    private const string VacanciesFile = "vacancies.json";

    public static List<Vacancy> LoadAll() => FileService.Load<List<Vacancy>>(VacanciesFile);

    public static void SaveAll(List<Vacancy> list) => FileService.Save(VacanciesFile, list);

    private static void NotifyMatchingWorkers(Vacancy vacancy, Employer employer)
    {
        try
        {
            var workers = AuthService.LoadWorkers();
            foreach (var w in workers)
            {
                bool matches = w.Cvs.Any(cv =>
                    cv.Skills.Any(s => vacancy.RequiredSkills.Contains(s, StringComparer.OrdinalIgnoreCase)));

                if (matches)
                {
                    NotificationService.CreateNotification(w.Id, UserType.Worker,
                        $"Sizin skillerinize uygun gelen vakansiya: '{vacancy.Position}' ({employer.Name} {employer.Surname})");
                }
            }
        }
        catch (Exception ex)
        {
            LogService.Log("Bildiris", $"Uygun Worker bildirisi gonderilerken xeta bash verdi!: {ex.Message}", "Error");
        }
    }

    public static Vacancy CreateVacancy(Employer employer, string position, string specialty,
        List<string> skills, string city, double? salaryMin, double? salaryMax)
    {
        var vacancies = LoadAll();
        int newId = vacancies.Count == 0 ? 1 : vacancies.Max(v => v.Id) + 1;

        var vacancy = new Vacancy
        {
            Id = newId,
            EmployerId = employer.Id,
            Position = position,
            Specialty = specialty,
            RequiredSkills = skills,
            City = city,
            SalaryMin = salaryMin,
            SalaryMax = salaryMax,
            PostedDate = DateTime.Now,
            IsActive = true
        };

        vacancies.Add(vacancy);
        SaveAll(vacancies);
        var employers = AuthService.LoadEmployers();
        var existing = employers.FirstOrDefault(e => e.Id == employer.Id);
        if (existing != null)
        {
            existing.Vacancies.Add(vacancy);
            AuthService.SaveEmployers(employers);
        }

        LogService.Log("Vakansiya", $"Yeni vakansiya yaradildi: {position} (Employer #{employer.Id})", "Success");

        NotifyMatchingWorkers(vacancy, employer);

        return vacancy;
    }

    public static void ApplyToVacancy(Worker worker, int vacancyId)
    {
        var vacancies = LoadAll();
        var vacancy = vacancies.FirstOrDefault(v => v.Id == vacancyId);
        if (vacancy == null)
            throw new VacancyNotFoundException($"#{vacancyId} nomreli vakansiya eks olunmur.");

        if (!vacancy.IsActive)
            throw new InvalidInputException("Bu vakansiya artiq movcud deyil.");

        if (vacancy.AppliedWorkerIds.Contains(worker.Id))
            throw new InvalidInputException("Siz artiq bu vakansiyaya muraciet etmisiniz.");

        vacancy.AppliedWorkerIds.Add(worker.Id);
        SaveAll(vacancies);

        var workers = AuthService.LoadWorkers();
        var existingWorker = workers.FirstOrDefault(w => w.Id == worker.Id);
        if (existingWorker != null && !existingWorker.AppliedVacancyIds.Contains(vacancyId))
        {
            existingWorker.AppliedVacancyIds.Add(vacancyId);
            AuthService.SaveWorkers(workers);
        }

        LogService.Log("Muraciet", $"Worker #{worker.Id} vakansiya #{vacancyId}-e muraciet etdi", "Success");

        NotificationService.CreateNotification(vacancy.EmployerId, UserType.Employer,
            $"{worker.Name} {worker.Surname} sizin '{vacancy.Position}' vakansiyaniza muraciet etdi.");
    }
}

public class Program
{
    private static int ReadSafeInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out int result))
                return result;
            Console.WriteLine("Zehmet olmasa duzgun reqem daxil edin.");
        }
    }

    private static double ReadSafeDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";
            if (double.TryParse(input, out double result))
                return result;
            Console.WriteLine("Zehmet olmasa duzgun eded daxil edin.");
        }
    }

    private static DateTime ReadSafeDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";
            if (DateTime.TryParseExact(input, "dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime result))
                return result;
            Console.WriteLine("Zehmet olmasa tarixi gg.aa.iiii(gun/ay/il) formatinda daxil edin (mes: 15.06.2023).");
        }
    }

    private static void ShowNotifications(int userId, UserType userType)
    {
        var notifications = NotificationService.GetUserNotifications(userId, userType);
        if (notifications.Count == 0)
        {
            Console.WriteLine("Hec bir bildirish yoxdur.Yeni bildiris olan zaman burada gosterilecek!.\n");
            return;
        }

        foreach (var n in notifications)
        {
            string marker = n.IsRead ? " " : "[YENI]";
            Console.WriteLine($"{marker} ({n.Date:dd.MM.yyyy HH:mm}) {n.Message}");
        }
        Console.WriteLine();

        NotificationService.MarkAllAsRead(userId, userType);
    }

    private static void SearchWorkers()
    {
        Console.Write("Seher (optional): ");
        string city = Console.ReadLine() ?? "";
        Console.Write("Ixtisas (optional): ");
        string specialty = Console.ReadLine() ?? "";
        Console.Write("Bacariq (optional): ");
        string skill = Console.ReadLine() ?? "";

        var results = FilterService.FilterWorkers(
            AuthService.LoadWorkers(),
            city: string.IsNullOrWhiteSpace(city) ? null : city,
            skill: string.IsNullOrWhiteSpace(skill) ? null : skill,
            specialty: string.IsNullOrWhiteSpace(specialty) ? null : specialty);

        if (results.Count == 0)
        {
            Console.WriteLine("Bu melumatlara uygun isci tapilmadi.\n");
            return;
        }

        foreach (var w in results)
        {
            Console.WriteLine(w);
            foreach (var cv in w.Cvs)
                Console.WriteLine($"    CV: {cv.Specialty} | Bacariqlar-: {string.Join(", ", cv.Skills)}");
        }
        Console.WriteLine();
    }

    private static void ShowMyVacancies(Employer employer)
    {
        var vacancies = VacancyService.LoadAll().Where(v => v.EmployerId == employer.Id).ToList();
        if (vacancies.Count == 0)
        {
            Console.WriteLine("Hele hec bir vakansiya yaratmamisiniz!\n");
            return;
        }

        var workers = AuthService.LoadWorkers();
        foreach (var v in vacancies)
        {
            Console.WriteLine(v);
            if (v.AppliedWorkerIds.Count > 0)
            {
                Console.WriteLine("  Muraciet edenler:");
                foreach (var workerId in v.AppliedWorkerIds)
                {
                    var w = workers.FirstOrDefault(x => x.Id == workerId);
                    if (w != null)
                        Console.WriteLine($"    - {w.Name} {w.Surname} (Tel: {w.Phone})");
                }
            }
        }
        Console.WriteLine();
    }

    private static void CreateNewVacancy(Employer employer)
    {
        try
        {
            Console.Write("Vezife: ");
            string position = Console.ReadLine() ?? "";
            Console.Write("Teleb olunan ixtisas: ");
            string specialty = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(position) || string.IsNullOrWhiteSpace(specialty))
                throw new InvalidInputException("Bu xana bosh buraxila bilmez! .");

            Console.Write("Teleb olunan bacariqlar (vergulle ayirin): ");
            string skillsInput = Console.ReadLine() ?? "";
            var skills = skillsInput
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            Console.Write("Seher: ");
            string city = Console.ReadLine() ?? "";

            Console.Write("Maas araligi gostermek isteyirsiniz? (b/x): ");
            double? salaryMin = null, salaryMax = null;
            if ((Console.ReadLine() ?? "").Trim().ToLower() == "b")
            {
                salaryMin = ReadSafeDouble("Minimum maas: ");
                salaryMax = ReadSafeDouble("Maksimum maas: ");
            }

            VacancyService.CreateVacancy(employer, position, specialty, skills, city, salaryMin, salaryMax);
            Console.WriteLine("\nVakansiya ugurla yaradildi!\n");
        }
        catch (InvalidInputException ex)
        {
            Console.WriteLine($"Xeta: {ex.Message}\n");
        }
        catch (Exception ex)
        {
            LogService.Log("Vakansiya", $"Vakansiya yaradilarken xeta bash verdi-: {ex.Message}", "Error");
            Console.WriteLine($"Gozlenilmez xeta: {ex.Message}\n");
        }
    }

    private static void EmployerMenu(Employer employer)
    {
        bool continueRunning = true;
        while (continueRunning)
        {
            try
            {
                Console.WriteLine("----- EMPLOYER MENYU -----");
                Console.WriteLine("1. Yeni vakansiya yarat");
                Console.WriteLine("2. Vakansiyalarimi goster");
                Console.WriteLine("3. Isci axtar (filter)");
                Console.WriteLine("4. Bildirislerim");
                Console.WriteLine("0. Cixis (Logout)");
                Console.Write("Sechim: ");
                string choice = Console.ReadLine() ?? "";
                Console.Clear();

                switch (choice)
                {
                    case "1": CreateNewVacancy(employer); break;
                    case "2": ShowMyVacancies(employer); break;
                    case "3": SearchWorkers(); break;
                    case "4": ShowNotifications(employer.Id, UserType.Employer); break;
                    case "0": continueRunning = false; break;
                    default: Console.WriteLine("Yanlis secim.\n"); break;
                }
            }
            catch (Exception ex)
            {
                LogService.Log("EmployerMenu", $"Xeta: {ex.Message}", "Error");
                Console.WriteLine($"Xeta bas verdi: {ex.Message}\n");
            }
        }
    }

    private static void ApplyToVacancy(Worker worker)
    {
        try
        {
            int id = ReadSafeInt("Muraciet etmek istediyiniz vakansiyanin ID-si: ");
            VacancyService.ApplyToVacancy(worker, id);
            Console.WriteLine("\nMuracietiniz ugurla gonderildi!\n");
        }
        catch (VacancyNotFoundException ex)
        {
            Console.WriteLine($"Xeta: {ex.Message}\n");
        }
        catch (InvalidInputException ex)
        {
            Console.WriteLine($"Xeta: {ex.Message}\n");
        }
        catch (Exception ex)
        {
            LogService.Log("Muraciet", $"Xeta: {ex.Message}", "Error");
            Console.WriteLine($"Gozlenilmez xeta: {ex.Message}\n");
        }
    }

    private static void SearchVacancies()
    {
        Console.Write("Seher (optional): ");
        string city = Console.ReadLine() ?? "";
        Console.Write("Ixtisas (optional): ");
        string specialty = Console.ReadLine() ?? "";
        Console.Write("Bacariq (optional): ");
        string skill = Console.ReadLine() ?? "";

        var results = FilterService.FilterVacancies(
            VacancyService.LoadAll(),
            city: string.IsNullOrWhiteSpace(city) ? null : city,
            specialty: string.IsNullOrWhiteSpace(specialty) ? null : specialty,
            skill: string.IsNullOrWhiteSpace(skill) ? null : skill);

        if (results.Count == 0)
        {
            Console.WriteLine("Bu melumatlara uygun vakansiya tapilmadi.\n");
            return;
        }

        foreach (var v in results)
            Console.WriteLine(v);
        Console.WriteLine();
    }

    private static void ShowAllVacancies()
    {
        var vacancies = VacancyService.LoadAll().Where(v => v.IsActive).ToList();
        if (vacancies.Count == 0)
        {
            Console.WriteLine("Hazirda aktif vakansiya yoxdur.\n");
            return;
        }

        foreach (var v in vacancies)
            Console.WriteLine(v);
        Console.WriteLine();
    }

    private static void ShowCvs(Worker worker)
    {
        var workers = AuthService.LoadWorkers();
        var existing = workers.FirstOrDefault(w => w.Id == worker.Id) ?? worker;

        if (existing.Cvs.Count == 0)
        {
            Console.WriteLine("Hele hec bir CV-elave etmemisiniz.\n");
            return;
        }

        foreach (var cv in existing.Cvs)
        {
            cv.Print();
            Console.WriteLine();
        }
    }

    private static CV ReadCvFromConsole(int id)
    {
        var cv = new CV { Id = id };

        Console.Write("Ixtisas: ");
        cv.Specialty = Console.ReadLine() ?? "";
        Console.Write("Oxudugu mekteb: ");
        cv.School = Console.ReadLine() ?? "";
        cv.UniversityEntryScore = ReadSafeDouble("Universitet qebul bali: ");

        Console.Write("Bacariqlar (vergulle ayirin, mes: C#,C++,Java): ");
        string skillsInput = Console.ReadLine() ?? "";
        cv.Skills = skillsInput
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

        Console.Write("Is tecrubeniz var? (b/x): ");
        string answer = (Console.ReadLine() ?? "").Trim().ToLower();
        if (answer == "b")
        {
            bool hasMore = true;
            while (hasMore)
            {
                var company = new CompanyExperience();
                Console.Write("  Sirket adi: ");
                company.CompanyName = Console.ReadLine() ?? "";
                Console.Write("  Vezife: ");
                company.Position = Console.ReadLine() ?? "";
                company.StartDate = ReadSafeDate("  Bashlama tarixi (gg.aa.iiii): ");

                Console.Write("  Hazirda isleyirsiniz? (h/x): ");
                string currentlyWorkingAnswer = (Console.ReadLine() ?? "").Trim().ToLower();
                if (currentlyWorkingAnswer != "h")
                    company.EndDate = ReadSafeDate("  Bitirme tarixi (gg.aa.iiii): ");

                cv.Companies.Add(company);

                Console.Write("  Daha bir is yeri elave edilsin? (b/x): ");
                hasMore = (Console.ReadLine() ?? "").Trim().ToLower() == "b";
            }
        }

        Console.Write("Xarici diller (mes: Ingilis-C2,Rus-b1, Boshdursa Enter): ");
        string languagesInput = Console.ReadLine() ?? "";
        if (!string.IsNullOrWhiteSpace(languagesInput))
        {
            foreach (var part in languagesInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var pieces = part.Split('-', StringSplitOptions.TrimEntries);
                cv.Languages.Add(new LanguageSkill
                {
                    Language = pieces.Length > 0 ? pieces[0] : part,
                    Level = pieces.Length > 1 ? pieces[1] : "-"
                });
            }
        }

        Console.Write("Ferqlenme diplomu var? (b/x): ");
        cv.HasHonorsDiploma = (Console.ReadLine() ?? "").Trim().ToLower() == "b";

        Console.Write("GitHub linki: ");
        cv.GithubLink = Console.ReadLine() ?? "";
        Console.Write("LinkedIn linki: ");
        cv.LinkedIn = Console.ReadLine() ?? "";

        return cv;
    }

    private static void DeleteCv(Worker worker)
    {
        try
        {
            var workers = AuthService.LoadWorkers();
            var existing = workers.FirstOrDefault(w => w.Id == worker.Id);
            if (existing == null || existing.Cvs.Count == 0)
            {
                Console.WriteLine("Hele hec bir CV-niz yoxdur.\n");
                return;
            }

            foreach (var cv in existing.Cvs)
                Console.WriteLine($"  CV #{cv.Id} - {cv.Specialty}");

            int id = ReadSafeInt("Silmek istediyiniz CV-nin ID-si: ");
            var target = existing.Cvs.FirstOrDefault(c => c.Id == id);
            if (target == null)
                throw new CvNotFoundException($"#{id} nomreli CV tapilmadi.");

            existing.Cvs.Remove(target);
            AuthService.SaveWorkers(workers);
            worker.Cvs = existing.Cvs;

            LogService.Log("CV", $"Worker #{worker.Id} CV #{id} sildi", "Success");
            Console.WriteLine("\nCV ugurla silindi!\n");
        }
        catch (CvNotFoundException ex)
        {
            Console.WriteLine($"Xeta: {ex.Message}\n");
        }
        catch (Exception ex)
        {
            LogService.Log("CV", $"CV silinerken xeta: {ex.Message}", "Error");
            Console.WriteLine($"Xeta: CV siline bilmedi - {ex.Message}\n");
        }
    }

    private static void UpdateCv(Worker worker)
    {
        try
        {
            var workers = AuthService.LoadWorkers();
            var existing = workers.FirstOrDefault(w => w.Id == worker.Id);
            if (existing == null || existing.Cvs.Count == 0)
            {
                Console.WriteLine("Hele hec bir CV-niz yoxdur.\n");
                return;
            }

            foreach (var cv in existing.Cvs)
                Console.WriteLine($"  CV #{cv.Id} - {cv.Specialty}");

            int id = ReadSafeInt("Yenilemek istediyiniz CV-nin ID-si: ");
            var target = existing.Cvs.FirstOrDefault(c => c.Id == id);
            if (target == null)
                throw new CvNotFoundException($"#{id} nomreli CV tapilmadi.");

            var updated = ReadCvFromConsole(id);
            int index = existing.Cvs.IndexOf(target);
            existing.Cvs[index] = updated;
            AuthService.SaveWorkers(workers);
            worker.Cvs = existing.Cvs;

            LogService.Log("CV", $"Worker #{worker.Id} CV #{id} yeniledi", "Success");
            Console.WriteLine("\nCV ugurla yenilendi!\n");
        }
        catch (CvNotFoundException ex)
        {
            Console.WriteLine($"Xeta: {ex.Message}\n");
        }
        catch (Exception ex)
        {
            LogService.Log("CV", $"CV yenilenerken xeta: {ex.Message}", "Error");
            Console.WriteLine($"Xeta: CV yenilene bilmedi - {ex.Message}\n");
        }
    }

    private static void AddCv(Worker worker)
    {
        try
        {
            int newId = worker.Cvs.Count == 0 ? 1 : worker.Cvs.Max(c => c.Id) + 1;
            var cv = ReadCvFromConsole(newId);
            worker.Cvs.Add(cv);

            var workers = AuthService.LoadWorkers();
            var existing = workers.FirstOrDefault(w => w.Id == worker.Id);
            if (existing != null)
            {
                existing.Cvs = worker.Cvs;
                AuthService.SaveWorkers(workers);
            }

            LogService.Log("CV", $"Worker #{worker.Id} yeni CV elave etdi (CV #{cv.Id})", "Success");
            Console.WriteLine("\nCV ugurla elave olundu!\n");
        }
        catch (Exception ex)
        {
            LogService.Log("CV", $"CV elave edilerken xeta: {ex.Message}", "Error");
            Console.WriteLine($"Xeta: CV elave edile bilmedi - {ex.Message}\n");
        }
    }

    private static void WorkerMenu(Worker worker)
    {
        bool continueRunning = true;
        while (continueRunning)
        {
            try
            {
                Console.WriteLine("----- WORKER MENYU -----");
                Console.WriteLine("1. CV elave et");
                Console.WriteLine("2. CV-lerimi goster");
                Console.WriteLine("3. CV yenile");
                Console.WriteLine("4. CV sil");
                Console.WriteLine("5. Butun vakansiyalara bax");
                Console.WriteLine("6. Vakansiya axtar (filter)");
                Console.WriteLine("7. Vakansiyaya muraciet et");
                Console.WriteLine("8. Bildirishlerim");
                Console.WriteLine("0. Cixish (Logout)");
                Console.Write("Secim: ");
                string choice = Console.ReadLine() ?? "";
                Console.Clear();

                switch (choice)
                {
                    case "1": AddCv(worker); break;
                    case "2": ShowCvs(worker); break;
                    case "3": UpdateCv(worker); break;
                    case "4": DeleteCv(worker); break;
                    case "5": ShowAllVacancies(); break;
                    case "6": SearchVacancies(); break;
                    case "7": ApplyToVacancy(worker); break;
                    case "8": ShowNotifications(worker.Id, UserType.Worker); break;
                    case "0": continueRunning = false; break;
                    default: Console.WriteLine("Sehv secim ettiniz!.\n"); break;
                }
            }
            catch (Exception ex)
            {
                LogService.Log("WorkerMenu", $"Xeta: {ex.Message}", "Error");
                Console.WriteLine($"Xeta bas verdi: {ex.Message}\n");
            }
        }
    }

    private static void Register()
    {
        Console.WriteLine("1. Worker (Isci) kimi qeydiyyat");
        Console.WriteLine("2. Employer (Ishveren) kimi qeydiyyat");
        Console.Write("Secim: ");
        string type = Console.ReadLine() ?? "";

        if (type != "1" && type != "2")
        {
            Console.WriteLine("Yanlis secim.\n");
            return;
        }

        try
        {
            Console.Write("Istifadeci adi: ");
            string username = Console.ReadLine() ?? "";
            Console.Write("Sifre: ");
            string password = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new InvalidInputException("Istifadeci adi veya sifre bosh ola bilmez!.");

            Console.Write("Ad: ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Soyad: ");
            string surname = Console.ReadLine() ?? "";
            Console.Write("Seher: ");
            string city = Console.ReadLine() ?? "";
            Console.Write("Telefon: ");
            string phone = Console.ReadLine() ?? "";
            int age = ReadSafeInt("Yas: ");

            if (type == "1")
            {
                var worker = AuthService.RegisterWorker(username, password, name, surname, city, phone, age);
                Console.WriteLine($"\nQeydiyyat ugurludur! Worker ID: {worker.Id}\n");
            }
            else
            {
                var employer = AuthService.RegisterEmployer(username, password, name, surname, city, phone, age);
                Console.WriteLine($"\nQeydiyyat ugurludur! Employer ID: {employer.Id}\n");
            }
        }
        catch (DuplicateUsernameException ex)
        {
            Console.WriteLine($"Xeta: {ex.Message}\n");
        }
        catch (InvalidInputException ex)
        {
            Console.WriteLine($"Xeta: {ex.Message}\n");
        }
        catch (Exception ex)
        {
            LogService.Log("Qeydiyyat", $"Gozlenilmez xeta: {ex.Message}", "Error");
            Console.WriteLine($"Gozlenilmez xeta: {ex.Message}\n");
        }
    }

    private static void Login()
    {
        Console.Write("Istifadeci adi: ");
        string username = Console.ReadLine() ?? "";
        Console.Write("Sifre: ");
        string password = Console.ReadLine() ?? "";

        try
        {
            var (user, type) = AuthService.Login(username, password);
            Console.WriteLine($"\nXosh gelmisiniz, {user.Name} {user.Surname}!\n");

            if (type == UserType.Worker)
                WorkerMenu((Worker)user);
            else
                EmployerMenu((Employer)user);
        }
        catch (UserNotFoundException ex)
        {
            Console.WriteLine($"Xeta: {ex.Message}\n");
        }
        catch (InvalidPasswordException ex)
        {
            Console.WriteLine($"Xeta: {ex.Message}\n");
        }
        catch (Exception ex)
        {
            LogService.Log("Login", $"Gozlenilmez xeta: {ex.Message}", "Error");
            Console.WriteLine($"Gozlenilmez xeta: {ex.Message}\n");
        }
    }

    private static bool MainMenu()
    {
        Console.WriteLine("=====================================");
        Console.WriteLine("      IS ELANLARI SISTEMI");
        Console.WriteLine("=====================================");
        Console.WriteLine("1. Daxil ol");
        Console.WriteLine("2. Qeydiyyatdan kech");
        Console.WriteLine("0. Cixish");
        Console.Write("Secim: ");

        string choice = Console.ReadLine() ?? "";
        Console.Clear();

        switch (choice)
        {
            case "1":
                Login();
                return true;
            case "2":
                Register();
                return true;
            case "0":
                return false;
            default:
                Console.WriteLine("Yanlis secim. Yeniden cehd edin.\n");
                return true;
        }
    }

    public static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        try
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
        }
        catch { }

        LogService.Log("Sistem", "Proqram bashladildi", "Ugurlu!");

        bool continueRunning = true;
        while (continueRunning)
        {
            try
            {
                continueRunning = MainMenu();
            }
            catch (Exception ex)
            {
                LogService.Log("Sistem", $"Gozlenilmez xeta: {ex.Message}", "Error");
                Console.WriteLine();
                Console.WriteLine($"Gozlenilmez xeta bash verdi: {ex.Message}");
                Console.WriteLine("Ana menyuya qayidilir...\n");
            }
        }

        LogService.Log("Sistem", "Proqram baglandi", "Success");
        Console.WriteLine("Sag olun! Cixish edilir...");
    }
}
