<!-- Generated from Library.Blocks.cs and Blocks. -->
# 仪表盘 · Dashboard

比较相邻周期的运行指标，查看趋势、触发来源和最近动态。

[打开交互预览](https://velaui.dotnetgeek.club/blocks?name=Dashboard) · [接入 Vela](../../README.md)

## 操作示例

切换 7、14、30 天，展开每日明细核对趋势，点击导出下载所选周期的 CSV。相同天数的上一周期用作对比基准。

## 接入步骤

1. 引用 Vela.Blazor 并加载 vela.css。复制 [blocks.css](../../samples/Vela.Docs/wwwroot/blocks.css)，在组件库样式之后引入。
2. 将下列文件放入同一组件目录。页面需要交互式渲染，模板沿用宿主的渲染模式。

   - [DashboardBlock.razor](../../samples/Vela.Docs/Blocks/DashboardBlock.razor)

3. 在 _Imports.razor 加入以下命名空间，并引入模板所在的命名空间。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

4. 在宿主页放置入口组件。

```razor
<DashboardBlock />
```

## 数据与回调

模板在本地生成 60 天的演示数据。触发方式按示例比例分配，最近动态独立于周期。接入业务时替换 runs、failures、Sources 和 activity，并按业务时区生成日期。自定义数据时同步调整图表纵轴和上期为零时的比较逻辑。

## DashboardBlock.razor

```razor
@using System.Globalization

<div class="vb-page vb-dashboard">
    <div class="vb-row">
        <div><h2>运行概览</h2><p>工作区内所有自动化任务的运行情况</p></div>
        <div class="vb-inline">
            <VToggleGroup Label="统计周期" Size="VSize.Small" Options="@periods" @bind-Value="period" />
            <a class="vb-download" href="@ExportUrl" download="@($"runs-{Days}d.csv")">
                <svg width="16" height="16" viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="1.6" aria-hidden="true">
                    <path d="M10 2v11m-4-4 4 4 4-4M3 13v4h14v-4"/>
                </svg>导出
            </a>
        </div>
    </div>
    <div class="vb-metrics" aria-live="polite">
        @foreach (var metric in Metrics)
        {
            <VCard>
                <div class="vb-row"><span>@metric.Name</span><VBadge Tone="@metric.Tone">@metric.Delta</VBadge></div>
                <strong>@metric.Value</strong>
                <small>对比前 @Days 天</small>
            </VCard>
        }
    </div>
    <div class="vb-panels">
        <VCard Class="vb-trend">
            <div class="vb-row">
                <h3>每日运行量</h3>
                <span class="vb-key">任务次数</span>
            </div>
            <div class="vb-plot">
                <div class="vb-axis" aria-hidden="true"><span>800</span><span>600</span><span>400</span><span>200</span><span>0</span></div>
                <svg viewBox="0 0 600 160" preserveAspectRatio="none" role="img"
                     aria-label="@($"最近 {Days} 天，单日最低 {Series.Min()} 次，最高 {Series.Max()} 次。明细见下方。")">
                    <defs>
                        <linearGradient id="@gradient" x1="0" y1="0" x2="0" y2="1">
                            <stop stop-color="currentColor" stop-opacity=".24"/>
                            <stop offset="1" stop-color="currentColor" stop-opacity=".015"/>
                        </linearGradient>
                    </defs>
                    <path d="M0 0H600 M0 40H600 M0 80H600 M0 120H600 M0 160H600" stroke="var(--vela-line)" stroke-dasharray="4 4"/>
                    <polygon points="@($"0,160 {Points} 600,160")" fill="@($"url(#{gradient})")"/>
                    <polyline points="@Points" fill="none" stroke="currentColor" stroke-width="2.4" vector-effect="non-scaling-stroke" stroke-linejoin="round"/>
                </svg>
                <div class="vb-dates">
                    @foreach (var i in new[] { 0, Days / 3, 2 * Days / 3, Days - 1 })
                    {
                        <span>@Date(i)</span>
                    }
                </div>
            </div>
            <VDisclosure Summary="查看每日明细">
                <VTable TItem="int" Caption="每日任务" Items="@Enumerable.Range(0, Days)" Dense ColumnCount="3">
                    <Header><th scope="col">日期</th><th scope="col">运行</th><th scope="col">失败</th></Header>
                    <RowTemplate Context="i"><td>@Date(i)</td><td>@Series[i]</td><td>@Failures[i]</td></RowTemplate>
                </VTable>
            </VDisclosure>
        </VCard>
        <VCard Class="vb-sources">
            <h3>触发方式</h3>
            <div class="vb-band" aria-hidden="true">
                @foreach (var part in Sources) { <i style="@($"flex:{part.Count}")"></i> }
            </div>
            @foreach (var part in Sources)
            {
                <div class="vb-row">
                    <span>@part.Name</span><strong>@part.Count.ToString("N0")</strong>
                    <small>@((100.0 * part.Count / Total).ToString("0.#"))%</small>
                </div>
            }
        </VCard>
    </div>
    <VCard Class="vb-activity">
        <h3>最近动态</h3>
        @foreach (var entry in activity)
        {
            <div class="vb-row">
                <VAvatar Size="VSize.Small" Name="@entry.Owner" />
                <div><strong>@entry.Task</strong><p>@entry.Owner · @entry.Time</p></div>
                <VBadge Tone="@entry.Tone">@entry.Result</VBadge>
            </div>
        }
    </VCard>
</div>

@code {
    readonly string gradient = $"trend-{Guid.NewGuid():N}";
    readonly VOption[] periods = [new("7", "7 天"), new("14", "14 天"), new("30", "30 天")];
    string? period = "14";
    int Days => int.Parse(period!, CultureInfo.InvariantCulture);
    readonly DateOnly end = DateOnly.FromDateTime(DateTime.Today);
    readonly int[] runs = Enumerable.Range(0, 60)
        .Select(i => 180 + 5 * i + (i * 89 % 233) - (i % 7 == 0 ? 120 : 0)).ToArray();
    readonly int[] failures = Enumerable.Range(0, 60).Select(i => 2 + i * 7 % 13).ToArray();
    int[] Series => runs[^Days..];
    int[] Failures => failures[^Days..];
    int Total => Series.Sum();
    string Date(int i) => end.AddDays(i - Days + 1).ToString("MM/dd", CultureInfo.InvariantCulture);
    string Points => string.Join(" ", Series.Select((n, i) =>
        FormattableString.Invariant($"{600.0 * i / (Days - 1):F2},{160 - n / 5.0:F2}")));

    record Metric(string Name, string Value, string Delta, VTone Tone);
    Metric[] Metrics
    {
        get
        {
            var previous = runs[^(2 * Days)..^Days].Sum();
            var missed = Failures.Sum();
            var before = failures[^(2 * Days)..^Days].Sum();
            return [
                Measure("任务运行", Total, previous),
                Measure("成功次数", Total - missed, previous - before),
                Measure("失败次数", missed, before, true)
            ];
        }
    }

    static Metric Measure(string name, int now, int previous, bool invert = false)
    {
        var change = 100.0 * (now - previous) / previous;
        var tone = change == 0 ? VTone.Neutral : (change > 0) != invert ? VTone.Success : VTone.Warning;
        return new(name, now.ToString("N0"), change.ToString("+0.0;-0.0;0") + "%", tone);
    }

    (string Name, int Count)[] Sources
    {
        get
        {
            int scheduled = Total * 52 / 100, webhook = Total * 31 / 100;
            return [("定时执行", scheduled), ("Webhook", webhook), ("手动触发", Total - scheduled - webhook)];
        }
    }

    string ExportUrl => "data:text/csv;charset=utf-8," + Uri.EscapeDataString("date,runs,failed\n" +
        string.Join("\n", Enumerable.Range(0, Days).Select(i =>
            FormattableString.Invariant($"{end.AddDays(i - Days + 1):yyyy-MM-dd},{Series[i]},{Failures[i]}"))));

    readonly (string Owner, string Task, string Time, string Result, VTone Tone)[] activity = [
        ("Sadie Wells", "发布航线图预览", "10:42", "已完成", VTone.Success),
        ("Owen Blake", "同步港口时刻表", "10:18", "等待重试", VTone.Warning),
        ("Nora Finch", "导出航行周报", "09:36", "已完成", VTone.Success)
    ];
}
```
