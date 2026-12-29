using static Vela.Docs.DocsLanguage;
namespace Vela.Docs.Workspace;

internal record Project(int Id, string Name, string Owner, string Summary, int Progress)
{
    internal static Project[] All => [
        new(1, "Atlas", L("林夏", "Lin Xia"), L("迁移设计系统，统一组件交互与主题。", "Migrate the design system and align interaction and themes."), 82),
        new(2, "Beacon", L("陈晨", "Chen Chen"), L("搭建客户反馈与任务追踪工作台。", "Build a customer feedback and task dashboard."), 56),
        new(3, "Orbit", L("苏远", "Su Yuan"), L("接入数据分析与周报自动生成。", "Connect analytics and automate weekly reports."), 34)
    ];

    internal static Project? Find(int id) => All.FirstOrDefault(p => p.Id == id);
}
