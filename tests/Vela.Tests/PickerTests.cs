using Bunit;
using Microsoft.AspNetCore.Components;
using Vela.Blazor;
using Xunit;

namespace Vela.Tests;

public sealed class PickerTests : BunitContext
{
    [Fact]
    public void StaticFormUsesNativeTypesAndBounds()
    {
        SetRendererInfo(new RendererInfo("Static", false));
        DateOnly? day = new DateOnly(2028, 2, 29);
        TimeOnly? time = new TimeOnly(22, 15, 10);
        var date = Render<VDatePicker>(p => p.Add(c => c.Value, day).Add(c => c.ValueExpression, () => day)
            .Add(c => c.Max, day));
        var clock = Render<VTimePicker>(p => p.Add(c => c.Value, time).Add(c => c.ValueExpression, () => time)
            .Add(c => c.Min, time).Add(c => c.Seconds, true));
        Assert.Equal("2028-02-29", date.Find("input[type=date]").GetAttribute("max"));
        Assert.Equal("22:15:10", clock.Find("input[type=time]").GetAttribute("min"));
        Assert.Empty(date.FindAll("[popover]"));
        Assert.Empty(clock.FindAll("[popover]"));
    }

    [Fact]
    public void DateRejectsManualOutOfRangeAndInvalidLeapDays()
    {
        SetRendererInfo(new RendererInfo("Server", true));
        JSInterop.Mode = JSRuntimeMode.Loose;
        DateOnly? day = null;
        var cut = Render<VDatePicker>(p => p.Add(c => c.ValueExpression, () => day).Add(c => c.ValueChanged, d => day = d)
            .Add(c => c.Min, new DateOnly(2027, 1, 1)).Add(c => c.Max, new DateOnly(2028, 2, 29)));
        cut.Find("input").Change("2027-02-29");
        cut.Find("input").Change("2028-03-01");
        Assert.Null(day);
        cut.Find("input").Change("2028-02-29");
        Assert.Equal(new DateOnly(2028, 2, 29), day);
        cut.Find("input").Change("");
        Assert.Null(day);
    }

    [Theory]
    [InlineData("disabled")]
    [InlineData("readonly")]
    public void LockedFieldsCannotOpenPicker(string attribute)
    {
        SetRendererInfo(new RendererInfo("Server", true));
        JSInterop.Mode = JSRuntimeMode.Loose;
        TimeOnly? value = null;
        var cut = Render<VTimePicker>(p => p.Add(c => c.ValueExpression, () => value)
            .Add(c => c.AdditionalAttributes, new Dictionary<string, object> { [attribute] = true }));
        Assert.True(cut.Find("[data-part=open]").HasAttribute("disabled"));
        Assert.Empty(cut.FindAll("[role=listbox]"));
    }

    [Fact]
    public void PartialHourCanBeSelectedWithoutCommittingUntilApply()
    {
        SetRendererInfo(new RendererInfo("WebAssembly", true));
        JSInterop.Mode = JSRuntimeMode.Loose;
        TimeOnly? value = new TimeOnly(10, 5);
        var cut = Render<VTimePicker>(p => p.Add(c => c.Value, value).Add(c => c.ValueExpression, () => value)
            .Add(c => c.ValueChanged, v => value = v).Add(c => c.Min, new TimeOnly(9, 27, 30))
            .Add(c => c.Max, new TimeOnly(11, 45)));
        cut.Find("[data-part=open]").Click();
        var hours = cut.FindAll("[role=listbox]")[0].QuerySelectorAll("button");
        Assert.True(hours[8].HasAttribute("disabled"));
        hours[9].Click();
        Assert.Equal(new TimeOnly(10, 5), value);
        Assert.Equal("28", cut.FindAll("[aria-selected=true]")[1].TextContent);
        cut.Find("[data-part=actions] button:last-child").Click();
        Assert.Equal(new TimeOnly(9, 28), value);
    }
}
