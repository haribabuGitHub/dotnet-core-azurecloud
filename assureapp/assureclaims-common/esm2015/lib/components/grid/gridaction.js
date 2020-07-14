/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/gridaction.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @enum {number} */
const Action = {
    SAVE: 0,
    RESTORE: 1,
    EXCEL: 2,
    PDF: 3,
    EDIT: 4,
    VISIBILTY: 5,
    REFRESH: 6,
};
export { Action };
Action[Action.SAVE] = 'SAVE';
Action[Action.RESTORE] = 'RESTORE';
Action[Action.EXCEL] = 'EXCEL';
Action[Action.PDF] = 'PDF';
Action[Action.EDIT] = 'EDIT';
Action[Action.VISIBILTY] = 'VISIBILTY';
Action[Action.REFRESH] = 'REFRESH';
/** @type {?} */
export const gridaction = [
    {
        value: Action.SAVE,
        iconName: 'save',
        label: 'save'
    },
    {
        value: Action.EDIT,
        iconName: 'create',
        label: 'edit'
    },
    {
        value: Action.RESTORE,
        iconName: 'restore',
        label: 'reload'
    },
    {
        value: Action.VISIBILTY,
        iconName: 'remove_red_eye',
        label: 'hideshow',
    },
    {
        value: Action.PDF,
        iconName: 'picture_as_pdf',
        label: 'pdf'
    },
    {
        value: Action.EXCEL,
        iconName: 'insert_drive_file',
        label: 'excel'
    },
];
/** @enum {number} */
const PagingAction = {
    First: 0,
    Next: 1,
    Prev: 2,
    Last: 3,
};
export { PagingAction };
PagingAction[PagingAction.First] = 'First';
PagingAction[PagingAction.Next] = 'Next';
PagingAction[PagingAction.Prev] = 'Prev';
PagingAction[PagingAction.Last] = 'Last';
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZGFjdGlvbi5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9ncmlkL2dyaWRhY3Rpb24udHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsTUFBWSxNQUFNO0lBQ2hCLElBQUksR0FBQTtJQUNKLE9BQU8sR0FBQTtJQUNQLEtBQUssR0FBQTtJQUNMLEdBQUcsR0FBQTtJQUNILElBQUksR0FBQTtJQUNKLFNBQVMsR0FBQTtJQUNULE9BQU8sR0FBQTtFQUNSOzs7Ozs7Ozs7O0FBRUQsTUFBTSxPQUFPLFVBQVUsR0FBRztJQUN4QjtRQUNFLEtBQUssRUFBRSxNQUFNLENBQUMsSUFBSTtRQUNsQixRQUFRLEVBQUUsTUFBTTtRQUNoQixLQUFLLEVBQUUsTUFBTTtLQUNkO0lBQ0Q7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLElBQUk7UUFDbEIsUUFBUSxFQUFFLFFBQVE7UUFDbEIsS0FBSyxFQUFFLE1BQU07S0FDZDtJQUNEO1FBQ0UsS0FBSyxFQUFFLE1BQU0sQ0FBQyxPQUFPO1FBQ3JCLFFBQVEsRUFBRSxTQUFTO1FBQ25CLEtBQUssRUFBRSxRQUFRO0tBQ2hCO0lBQ0Q7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLFNBQVM7UUFDdkIsUUFBUSxFQUFFLGdCQUFnQjtRQUMxQixLQUFLLEVBQUUsVUFBVTtLQUNsQjtJQUNEO1FBQ0UsS0FBSyxFQUFFLE1BQU0sQ0FBQyxHQUFHO1FBQ2pCLFFBQVEsRUFBRSxnQkFBZ0I7UUFDMUIsS0FBSyxFQUFFLEtBQUs7S0FDYjtJQUNEO1FBQ0UsS0FBSyxFQUFFLE1BQU0sQ0FBQyxLQUFLO1FBQ25CLFFBQVEsRUFBRSxtQkFBbUI7UUFDN0IsS0FBSyxFQUFFLE9BQU87S0FDZjtDQUNGOztBQUVELE1BQVksWUFBWTtJQUN0QixLQUFLLEdBQUE7SUFDTCxJQUFJLEdBQUE7SUFDSixJQUFJLEdBQUE7SUFDSixJQUFJLEdBQUE7RUFDTCIsInNvdXJjZXNDb250ZW50IjpbImV4cG9ydCBlbnVtIEFjdGlvbiB7XHJcbiAgU0FWRSxcclxuICBSRVNUT1JFLFxyXG4gIEVYQ0VMLFxyXG4gIFBERixcclxuICBFRElULFxyXG4gIFZJU0lCSUxUWSxcclxuICBSRUZSRVNIXHJcbn1cclxuXHJcbmV4cG9ydCBjb25zdCBncmlkYWN0aW9uID0gW1xyXG4gIHtcclxuICAgIHZhbHVlOiBBY3Rpb24uU0FWRSxcclxuICAgIGljb25OYW1lOiAnc2F2ZScsXHJcbiAgICBsYWJlbDogJ3NhdmUnXHJcbiAgfSxcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLkVESVQsXHJcbiAgICBpY29uTmFtZTogJ2NyZWF0ZScsXHJcbiAgICBsYWJlbDogJ2VkaXQnXHJcbiAgfSxcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLlJFU1RPUkUsXHJcbiAgICBpY29uTmFtZTogJ3Jlc3RvcmUnLFxyXG4gICAgbGFiZWw6ICdyZWxvYWQnXHJcbiAgfSxcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLlZJU0lCSUxUWSxcclxuICAgIGljb25OYW1lOiAncmVtb3ZlX3JlZF9leWUnLFxyXG4gICAgbGFiZWw6ICdoaWRlc2hvdycsXHJcbiAgfSxcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLlBERixcclxuICAgIGljb25OYW1lOiAncGljdHVyZV9hc19wZGYnLFxyXG4gICAgbGFiZWw6ICdwZGYnXHJcbiAgfSxcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLkVYQ0VMLFxyXG4gICAgaWNvbk5hbWU6ICdpbnNlcnRfZHJpdmVfZmlsZScsXHJcbiAgICBsYWJlbDogJ2V4Y2VsJ1xyXG4gIH0sXHJcbl07XHJcblxyXG5leHBvcnQgZW51bSBQYWdpbmdBY3Rpb24ge1xyXG4gIEZpcnN0LFxyXG4gIE5leHQsXHJcbiAgUHJldixcclxuICBMYXN0XHJcbn1cclxuXHJcblxyXG4iXX0=