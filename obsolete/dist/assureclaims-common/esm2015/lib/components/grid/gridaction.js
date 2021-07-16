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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZGFjdGlvbi5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9ncmlkL2dyaWRhY3Rpb24udHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsTUFBWSxNQUFNO0lBQ2hCLElBQUksR0FBQTtJQUNKLE9BQU8sR0FBQTtJQUNQLEtBQUssR0FBQTtJQUNMLEdBQUcsR0FBQTtJQUNILElBQUksR0FBQTtJQUNKLFNBQVMsR0FBQTtJQUNULE9BQU8sR0FBQTtFQUNSOzs7Ozs7Ozs7O0FBRUQsTUFBTSxPQUFPLFVBQVUsR0FBRztJQUN4QjtRQUNFLEtBQUssRUFBRSxNQUFNLENBQUMsSUFBSTtRQUNsQixRQUFRLEVBQUUsTUFBTTtRQUNoQixLQUFLLEVBQUUsTUFBTTtRQUNiLElBQUksRUFBRSxJQUFJO0tBQ1g7SUFDRDtRQUNFLEtBQUssRUFBRSxNQUFNLENBQUMsSUFBSTtRQUNsQixRQUFRLEVBQUUsUUFBUTtRQUNsQixLQUFLLEVBQUUsTUFBTTtRQUNiLElBQUksRUFBRSxJQUFJO0tBQ1g7SUFDRDtRQUNFLEtBQUssRUFBRSxNQUFNLENBQUMsT0FBTztRQUNyQixRQUFRLEVBQUUsU0FBUztRQUNuQixLQUFLLEVBQUUsUUFBUTtRQUNmLElBQUksRUFBRSxJQUFJO1FBQ1YsSUFBSSxFQUFFLFlBQVk7S0FDbkI7SUFDRDtRQUNFLEtBQUssRUFBRSxNQUFNLENBQUMsU0FBUztRQUN2QixRQUFRLEVBQUUsZ0JBQWdCO1FBQzFCLEtBQUssRUFBRSxVQUFVO1FBQ2pCLElBQUksRUFBRSxJQUFJO0tBQ1g7SUFDRDtRQUNFLEtBQUssRUFBRSxNQUFNLENBQUMsR0FBRztRQUNqQixRQUFRLEVBQUUsZ0JBQWdCO1FBQzFCLEtBQUssRUFBRSxLQUFLO1FBQ1osSUFBSSxFQUFFLEtBQUs7UUFDWCxJQUFJLEVBQUUsUUFBUTtLQUNmO0lBQ0Q7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLEtBQUs7UUFDbkIsUUFBUSxFQUFFLG1CQUFtQjtRQUM3QixLQUFLLEVBQUUsT0FBTztRQUNkLElBQUksRUFBRSxLQUFLO1FBQ1gsSUFBSSxFQUFFLFVBQVU7S0FDakI7Q0FDRjs7QUFFRCxNQUFZLFlBQVk7SUFDdEIsS0FBSyxHQUFBO0lBQ0wsSUFBSSxHQUFBO0lBQ0osSUFBSSxHQUFBO0lBQ0osSUFBSSxHQUFBO0VBQ0wiLCJzb3VyY2VzQ29udGVudCI6WyJleHBvcnQgZW51bSBBY3Rpb24ge1xyXG4gIFNBVkUsXHJcbiAgUkVTVE9SRSxcclxuICBFWENFTCxcclxuICBQREYsXHJcbiAgRURJVCxcclxuICBWSVNJQklMVFksXHJcbiAgUkVGUkVTSFxyXG59XHJcblxyXG5leHBvcnQgY29uc3QgZ3JpZGFjdGlvbiA9IFtcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLlNBVkUsXHJcbiAgICBpY29uTmFtZTogJ3NhdmUnLFxyXG4gICAgbGFiZWw6ICdzYXZlJyxcclxuICAgIGhpZGU6IHRydWVcclxuICB9LFxyXG4gIHtcclxuICAgIHZhbHVlOiBBY3Rpb24uRURJVCxcclxuICAgIGljb25OYW1lOiAnY3JlYXRlJyxcclxuICAgIGxhYmVsOiAnZWRpdCcsXHJcbiAgICBoaWRlOiB0cnVlXHJcbiAgfSxcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLlJFU1RPUkUsXHJcbiAgICBpY29uTmFtZTogJ3Jlc3RvcmUnLFxyXG4gICAgbGFiZWw6ICdSZWxvYWQnLFxyXG4gICAgaGlkZTogdHJ1ZSxcclxuICAgIG5hbWU6ICd0bHRyZWZyZXNoJyxcclxuICB9LFxyXG4gIHtcclxuICAgIHZhbHVlOiBBY3Rpb24uVklTSUJJTFRZLFxyXG4gICAgaWNvbk5hbWU6ICdyZW1vdmVfcmVkX2V5ZScsXHJcbiAgICBsYWJlbDogJ2hpZGVzaG93JyxcclxuICAgIGhpZGU6IHRydWVcclxuICB9LFxyXG4gIHtcclxuICAgIHZhbHVlOiBBY3Rpb24uUERGLFxyXG4gICAgaWNvbk5hbWU6ICdwaWN0dXJlX2FzX3BkZicsXHJcbiAgICBsYWJlbDogJ1BERicsXHJcbiAgICBoaWRlOiBmYWxzZSxcclxuICAgIG5hbWU6ICdsYmxwZGYnXHJcbiAgfSxcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLkVYQ0VMLFxyXG4gICAgaWNvbk5hbWU6ICdpbnNlcnRfZHJpdmVfZmlsZScsXHJcbiAgICBsYWJlbDogJ0V4Y2VsJyxcclxuICAgIGhpZGU6IGZhbHNlLFxyXG4gICAgbmFtZTogJ2xibGV4Y2VsJ1xyXG4gIH0sXHJcbl07XHJcblxyXG5leHBvcnQgZW51bSBQYWdpbmdBY3Rpb24ge1xyXG4gIEZpcnN0LFxyXG4gIE5leHQsXHJcbiAgUHJldixcclxuICBMYXN0XHJcbn1cclxuXHJcblxyXG4iXX0=