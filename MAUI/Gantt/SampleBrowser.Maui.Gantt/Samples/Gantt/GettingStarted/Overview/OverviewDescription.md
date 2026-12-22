# Getting Started - Overview

## Overview

`SfGantt` bound to a list of tasks through `GanttTaskFields`: a software release plan with 33 tasks, parent groups, milestones and finish-to-start predecessors.

## Features Demonstrated

- `DataSource` binding and `GanttTaskFields`
- Hierarchy with expand / collapse
- Task bars, progress labels, milestones, dependency lines
- Date-only grid columns with `Format="MM/dd/yyyy"` and `DateFormat`
- A stretching Name column (`ColumnWidthMode="Fill"`) so the grid always fills its pane
- Single selection synchronized between tree grid and chart

## Usage

```xml
<gantt:SfGantt DataSource="{Binding Tasks}" DateFormat="MM/dd/yyyy">
    <gantt:SfGantt.Columns>
        <gantt:GanttColumn MappingName="Name" HeaderText="Name" MinimumWidth="150" ColumnWidthMode="Fill" />
    </gantt:SfGantt.Columns>
    <gantt:SfGantt.LabelSettings>
        <gantt:GanttLabelSettings TaskLabel="Progress" />
    </gantt:SfGantt.LabelSettings>
    <gantt:SfGantt.GanttTaskFields>
        <gantt:GanttTaskFields Id="Id" Name="Name"
                               StartDate="StartDate" EndDate="EndDate"
                               Progress="Progress" Child="Children"
                               Dependency="Predecessors" Milestone="IsMilestone" />
    </gantt:SfGantt.GanttTaskFields>
</gantt:SfGantt>
```

## API References

`SfGantt`, `GanttTaskFields`, `GanttColumn`, `GanttLabelSettings`
