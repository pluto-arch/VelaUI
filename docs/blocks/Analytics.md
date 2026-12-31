<!-- Generated from Library.Blocks.cs and Blocks. -->
# 数据分析中心 · Analytics

按模型和周期分析调用次数、费用及明细。

[打开交互预览](https://velaui.dotnetgeek.club/blocks?name=Analytics) · [接入 Vela](../../README.md)

## 操作示例

切换近两周，选择 Swift。对照每周趋势和各模型占比，核对汇总与明细，隐藏不需要的列后导出 CSV。

## 接入步骤

1. 引用 Vela.Blazor 并加载 vela.css。复制 [blocks.css](../../samples/Vela.Docs/wwwroot/blocks.css)，在组件库样式之后引入。
2. 将下列文件放入同一组件目录。页面需要交互式渲染，模板沿用宿主的渲染模式。

   - [AnalyticsCenter.razor](../../samples/Vela.Docs/Blocks/AnalyticsCenter.razor)

3. 在 _Imports.razor 加入以下命名空间，并引入模板所在的命名空间。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

4. 在宿主页放置入口组件。

```razor
<AnalyticsCenter />
```

## 数据与回调

Report 生成模拟用量。替换为业务查询并明确时区和币种，保持指标和明细使用同一筛选范围。示例仅导出当前筛选的本地数据。

## AnalyticsCenter.razor

```razor
<div class="vb-page vb-console">
    <div class="vb-row">
        <div><h2>用量分析</h2><p>模型调用与费用</p></div>
        <VToggleGroup Label="统计范围" Options="periods" @bind-Value="period" />
    </div>
    <VField Label="模型范围" Hint="未选择时统计全部模型">
        <VMultiSelect Options="models" Placeholder="全部模型" @bind-Value="filter" Searchable="false" />
    </VField>
    @{ var data = Report; }
    <div class="vb-metrics">
        <VCard><small>总调用次数</small><strong>@data.Sum(d => d.Calls).ToString("N0")</strong></VCard>
        <VCard><small>费用合计</small><strong>¥ @data.Sum(d => d.Cost).ToString("N2")</strong></VCard>
        <VCard><small>活跃模型</small><strong>@data.Select(d => d.Name).Distinct().Count()</strong></VCard>
    </div>
    <div class="vb-panels vb-insights">
        <VChart Title="每周调用量" Kind="VChartKind.Area" Items="@Weekly(data)" Unit=" 次" />
        <VChart Title="各模型调用次数" Kind="VChartKind.Donut" Items="@Breakdown(data)" />
    </div>
    <VDataGrid TItem="Usage" @key="period" Caption="用量明细" Items="data" RowKey="r => r.Id" Columns="columns"
               MultiSort ColumnPicker Exportable ExportName="usage.csv" Searchable="false" PageSize="4" Dense />
</div>

@code {
    private sealed record Usage(int Week, string Name, int Calls, decimal Cost)
    {
        public string Id => $"{Week}-{Name}";
    }
    private readonly VOption[] periods = [new("2","近两周"),new("4","近四周")];
    private readonly VOption[] models = [new("Atlas","Atlas"),new("Swift","Swift"),new("Nova","Nova")];
    private string period = "4";
    private string[] filter = [];
    private readonly VGridColumn<Usage>[] columns = [
        new("week","周次",r => r.Week),new("model","模型",r => r.Name),
        new("calls","调用次数",r => r.Calls),new("cost","费用（元）",r => r.Cost)
    ];
    private Usage[] Report => Enumerable.Range(1,4).Where(w => w > 4 - int.Parse(period))
        .SelectMany(w => models.Select((model,i) =>
        {
            var calls = (i+1)*153 + w*41;
            return new Usage(w,model.Value,calls,calls*(i+1)*0.02m);
        })).Where(r => filter.Length == 0 || filter.Contains(r.Name)).ToArray();

    private static VDataPoint[] Weekly(Usage[] rows) => rows.GroupBy(r => r.Week)
        .Select(g => new VDataPoint($"第 {g.Key} 周",g.Sum(r => r.Calls))).ToArray();

    private static VDataPoint[] Breakdown(Usage[] rows) => rows.GroupBy(r => r.Name)
        .Select(g => new VDataPoint(g.Key,g.Sum(r => r.Calls))).ToArray();
}
```
