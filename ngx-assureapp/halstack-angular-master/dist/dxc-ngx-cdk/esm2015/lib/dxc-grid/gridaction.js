export var Action;
(function (Action) {
    Action[Action["SAVE"] = 0] = "SAVE";
    Action[Action["RESTORE"] = 1] = "RESTORE";
    Action[Action["EXCEL"] = 2] = "EXCEL";
    Action[Action["PDF"] = 3] = "PDF";
    Action[Action["EDIT"] = 4] = "EDIT";
    Action[Action["VISIBILTY"] = 5] = "VISIBILTY";
    Action[Action["REFRESH"] = 6] = "REFRESH";
})(Action || (Action = {}));
export const gridaction = [
    {
        value: Action.SAVE,
        iconName: 'save',
        label: 'save',
        hide: true
    },
    {
        value: Action.EDIT,
        iconName: 'create',
        label: 'edit',
        hide: true
    },
    {
        value: Action.RESTORE,
        iconName: 'restore',
        label: 'Reload',
        hide: true,
        name: 'tltrefresh',
    },
    {
        value: Action.VISIBILTY,
        iconName: 'remove_red_eye',
        label: 'hideshow',
        hide: true
    },
    {
        value: Action.PDF,
        iconName: 'picture_as_pdf',
        label: 'PDF',
        hide: false,
        name: 'lblpdf'
    },
    {
        value: Action.EXCEL,
        iconName: 'insert_drive_file',
        label: 'Excel',
        hide: false,
        name: 'lblexcel'
    },
];
export var PagingAction;
(function (PagingAction) {
    PagingAction[PagingAction["First"] = 0] = "First";
    PagingAction[PagingAction["Next"] = 1] = "Next";
    PagingAction[PagingAction["Prev"] = 2] = "Prev";
    PagingAction[PagingAction["Last"] = 3] = "Last";
})(PagingAction || (PagingAction = {}));
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZGFjdGlvbi5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWdyaWQvZ3JpZGFjdGlvbi50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxNQUFNLENBQU4sSUFBWSxNQVFYO0FBUkQsV0FBWSxNQUFNO0lBQ2hCLG1DQUFJLENBQUE7SUFDSix5Q0FBTyxDQUFBO0lBQ1AscUNBQUssQ0FBQTtJQUNMLGlDQUFHLENBQUE7SUFDSCxtQ0FBSSxDQUFBO0lBQ0osNkNBQVMsQ0FBQTtJQUNULHlDQUFPLENBQUE7QUFDVCxDQUFDLEVBUlcsTUFBTSxLQUFOLE1BQU0sUUFRakI7QUFFRCxNQUFNLENBQUMsTUFBTSxVQUFVLEdBQUc7SUFDeEI7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLElBQUk7UUFDbEIsUUFBUSxFQUFFLE1BQU07UUFDaEIsS0FBSyxFQUFFLE1BQU07UUFDYixJQUFJLEVBQUUsSUFBSTtLQUNYO0lBQ0Q7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLElBQUk7UUFDbEIsUUFBUSxFQUFFLFFBQVE7UUFDbEIsS0FBSyxFQUFFLE1BQU07UUFDYixJQUFJLEVBQUUsSUFBSTtLQUNYO0lBQ0Q7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLE9BQU87UUFDckIsUUFBUSxFQUFFLFNBQVM7UUFDbkIsS0FBSyxFQUFFLFFBQVE7UUFDZixJQUFJLEVBQUUsSUFBSTtRQUNWLElBQUksRUFBRSxZQUFZO0tBQ25CO0lBQ0Q7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLFNBQVM7UUFDdkIsUUFBUSxFQUFFLGdCQUFnQjtRQUMxQixLQUFLLEVBQUUsVUFBVTtRQUNqQixJQUFJLEVBQUUsSUFBSTtLQUNYO0lBQ0Q7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLEdBQUc7UUFDakIsUUFBUSxFQUFFLGdCQUFnQjtRQUMxQixLQUFLLEVBQUUsS0FBSztRQUNaLElBQUksRUFBRSxLQUFLO1FBQ1gsSUFBSSxFQUFFLFFBQVE7S0FDZjtJQUNEO1FBQ0UsS0FBSyxFQUFFLE1BQU0sQ0FBQyxLQUFLO1FBQ25CLFFBQVEsRUFBRSxtQkFBbUI7UUFDN0IsS0FBSyxFQUFFLE9BQU87UUFDZCxJQUFJLEVBQUUsS0FBSztRQUNYLElBQUksRUFBRSxVQUFVO0tBQ2pCO0NBQ0YsQ0FBQztBQUVGLE1BQU0sQ0FBTixJQUFZLFlBS1g7QUFMRCxXQUFZLFlBQVk7SUFDdEIsaURBQUssQ0FBQTtJQUNMLCtDQUFJLENBQUE7SUFDSiwrQ0FBSSxDQUFBO0lBQ0osK0NBQUksQ0FBQTtBQUNOLENBQUMsRUFMVyxZQUFZLEtBQVosWUFBWSxRQUt2QiIsInNvdXJjZXNDb250ZW50IjpbImV4cG9ydCBlbnVtIEFjdGlvbiB7XHJcbiAgU0FWRSxcclxuICBSRVNUT1JFLFxyXG4gIEVYQ0VMLFxyXG4gIFBERixcclxuICBFRElULFxyXG4gIFZJU0lCSUxUWSxcclxuICBSRUZSRVNIXHJcbn1cclxuXHJcbmV4cG9ydCBjb25zdCBncmlkYWN0aW9uID0gW1xyXG4gIHtcclxuICAgIHZhbHVlOiBBY3Rpb24uU0FWRSxcclxuICAgIGljb25OYW1lOiAnc2F2ZScsXHJcbiAgICBsYWJlbDogJ3NhdmUnLFxyXG4gICAgaGlkZTogdHJ1ZVxyXG4gIH0sXHJcbiAge1xyXG4gICAgdmFsdWU6IEFjdGlvbi5FRElULFxyXG4gICAgaWNvbk5hbWU6ICdjcmVhdGUnLFxyXG4gICAgbGFiZWw6ICdlZGl0JyxcclxuICAgIGhpZGU6IHRydWVcclxuICB9LFxyXG4gIHtcclxuICAgIHZhbHVlOiBBY3Rpb24uUkVTVE9SRSxcclxuICAgIGljb25OYW1lOiAncmVzdG9yZScsXHJcbiAgICBsYWJlbDogJ1JlbG9hZCcsXHJcbiAgICBoaWRlOiB0cnVlLFxyXG4gICAgbmFtZTogJ3RsdHJlZnJlc2gnLFxyXG4gIH0sXHJcbiAge1xyXG4gICAgdmFsdWU6IEFjdGlvbi5WSVNJQklMVFksXHJcbiAgICBpY29uTmFtZTogJ3JlbW92ZV9yZWRfZXllJyxcclxuICAgIGxhYmVsOiAnaGlkZXNob3cnLFxyXG4gICAgaGlkZTogdHJ1ZVxyXG4gIH0sXHJcbiAge1xyXG4gICAgdmFsdWU6IEFjdGlvbi5QREYsXHJcbiAgICBpY29uTmFtZTogJ3BpY3R1cmVfYXNfcGRmJyxcclxuICAgIGxhYmVsOiAnUERGJyxcclxuICAgIGhpZGU6IGZhbHNlLFxyXG4gICAgbmFtZTogJ2xibHBkZidcclxuICB9LFxyXG4gIHtcclxuICAgIHZhbHVlOiBBY3Rpb24uRVhDRUwsXHJcbiAgICBpY29uTmFtZTogJ2luc2VydF9kcml2ZV9maWxlJyxcclxuICAgIGxhYmVsOiAnRXhjZWwnLFxyXG4gICAgaGlkZTogZmFsc2UsXHJcbiAgICBuYW1lOiAnbGJsZXhjZWwnXHJcbiAgfSxcclxuXTtcclxuXHJcbmV4cG9ydCBlbnVtIFBhZ2luZ0FjdGlvbiB7XHJcbiAgRmlyc3QsXHJcbiAgTmV4dCxcclxuICBQcmV2LFxyXG4gIExhc3RcclxufVxyXG5cclxuXHJcbiJdfQ==