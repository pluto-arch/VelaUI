using System.ComponentModel.DataAnnotations;

namespace Vela.Admin.Data;

public sealed record Member(int Id, string Name, string Email, string Role, bool Enabled, DateOnly Joined);

public sealed class MemberDraft
{
    [Required(ErrorMessage = "请输入姓名"), StringLength(30, ErrorMessage = "姓名最多 30 个字符")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "请输入邮箱"), EmailAddress(ErrorMessage = "请输入有效邮箱")]
    [StringLength(120, ErrorMessage = "邮箱最多 120 个字符")]
    public string? Email { get; set; }

    public string Role { get; set; } = Team.Viewer;
    public bool Enabled { get; set; } = true;
}

public sealed class Preferences
{
    [Required(ErrorMessage = "请输入工作区名称"), StringLength(24, ErrorMessage = "最多 24 个字符")]
    public string? Name { get; set; } = "Vela Admin";
    public string DefaultRole { get; set; } = Team.Viewer;
    public bool Dense { get; set; }
}

// One in-memory directory per demo sign-in. Member records never grant login access.
public class Team(bool canEdit)
{
    public const string Admin = "管理员", Viewer = "只读访客";
    public static readonly string[] Roles = [Admin, Viewer];
    private readonly Lock gate = new();
    protected readonly List<Member> members = Seed();
    protected int nextId = 13;
    public bool CanEdit { get; } = canEdit;
    public Preferences Options { get; protected set; } = new();
    public string Theme { get; set; } = "system";
    public bool? Collapsed { get; set; }
    public event Action? Changed;

    public Member[] Members { get { lock (gate) return members.ToArray(); } }
    public Member? Find(int id) { lock (gate) return members.Find(m => m.Id == id); }

    protected virtual Task ChangedAsync()
    {
        Changed?.Invoke();
        return Task.CompletedTask;
    }

    public virtual async Task<string?> SaveAsync(int? id, MemberDraft draft)
    {
        if (!CanEdit) return "当前身份没有编辑权限。";
        if (!Validator.TryValidateObject(draft, new(draft), null, true) || !Roles.Contains(draft.Role))
            return "请检查成员信息。";
        lock (gate)
        {
            string email = draft.Email!.Trim(), name = draft.Name!.Trim();
            if (members.Any(m => m.Id != id && m.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                return "此邮箱已被其他成员使用。";
            if (id is int key)
            {
                var index = members.FindIndex(m => m.Id == key);
                if (index < 0) return "成员已不存在，请刷新列表。";
                members[index] = new(key, name, email, draft.Role, draft.Enabled, members[index].Joined);
            }
            else members.Insert(0, new(nextId++, name, email, draft.Role, draft.Enabled, Today));
        }
        await ChangedAsync();
        return null;
    }

    public virtual Task RemoveAsync(int id)
    {
        if (!CanEdit) throw new UnauthorizedAccessException();
        lock (gate) members.RemoveAll(m => m.Id == id);
        return ChangedAsync();
    }

    public virtual Task ConfigureAsync(Preferences draft)
    {
        if (!CanEdit) throw new UnauthorizedAccessException();
        Validator.ValidateObject(draft, new(draft), true);
        if (!Roles.Contains(draft.DefaultRole)) throw new ArgumentException(nameof(draft.DefaultRole));
        Options = new() { Name = draft.Name!.Trim(), Dense = draft.Dense, DefaultRole = draft.DefaultRole };
        return ChangedAsync();
    }

    public static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    private static List<Member> Seed()
    {
        string[] names = [
            "Nora Finch", "Owen Blake", "Iris Lane", "Sadie Wells", "Theo Frost", "Finn Hale",
            "Miles Reed", "Ruby West", "Ava Quinn", "Wren Porter", "Jude Ellis", "Eden Blair"
        ];
        int[] days = [0, 1, 1, 2, 5, 6, 6, 7, 9, 11, 12, 16];
        return names.Select((name, i) => new Member(i+1, name, $"{name.Split(' ')[0].ToLowerInvariant()}@example.com",
            i is 1 or 3 or 8 ? Admin : Viewer, i is not (2 or 7), Today.AddDays(-days[i]))).ToList();
    }
}
