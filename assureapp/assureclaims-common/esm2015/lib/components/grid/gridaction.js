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
        label: 'reload',
        hide: true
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
        label: 'pdf',
        hide: false
    },
    {
        value: Action.EXCEL,
        iconName: 'insert_drive_file',
        label: 'excel',
        hide: false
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZGFjdGlvbi5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9ncmlkL2dyaWRhY3Rpb24udHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsTUFBWSxNQUFNO0lBQ2hCLElBQUksR0FBQTtJQUNKLE9BQU8sR0FBQTtJQUNQLEtBQUssR0FBQTtJQUNMLEdBQUcsR0FBQTtJQUNILElBQUksR0FBQTtJQUNKLFNBQVMsR0FBQTtJQUNULE9BQU8sR0FBQTtFQUNSOzs7Ozs7Ozs7O0FBRUQsTUFBTSxPQUFPLFVBQVUsR0FBRztJQUN4QjtRQUNFLEtBQUssRUFBRSxNQUFNLENBQUMsSUFBSTtRQUNsQixRQUFRLEVBQUUsTUFBTTtRQUNoQixLQUFLLEVBQUUsTUFBTTtRQUNiLElBQUksRUFBRSxJQUFJO0tBQ1g7SUFDRDtRQUNFLEtBQUssRUFBRSxNQUFNLENBQUMsSUFBSTtRQUNsQixRQUFRLEVBQUUsUUFBUTtRQUNsQixLQUFLLEVBQUUsTUFBTTtRQUNiLElBQUksRUFBRSxJQUFJO0tBQ1g7SUFDRDtRQUNFLEtBQUssRUFBRSxNQUFNLENBQUMsT0FBTztRQUNyQixRQUFRLEVBQUUsU0FBUztRQUNuQixLQUFLLEVBQUUsUUFBUTtRQUNmLElBQUksRUFBRSxJQUFJO0tBQ1g7SUFDRDtRQUNFLEtBQUssRUFBRSxNQUFNLENBQUMsU0FBUztRQUN2QixRQUFRLEVBQUUsZ0JBQWdCO1FBQzFCLEtBQUssRUFBRSxVQUFVO1FBQ2pCLElBQUksRUFBRSxJQUFJO0tBQ1g7SUFDRDtRQUNFLEtBQUssRUFBRSxNQUFNLENBQUMsR0FBRztRQUNqQixRQUFRLEVBQUUsZ0JBQWdCO1FBQzFCLEtBQUssRUFBRSxLQUFLO1FBQ1osSUFBSSxFQUFFLEtBQUs7S0FDWjtJQUNEO1FBQ0UsS0FBSyxFQUFFLE1BQU0sQ0FBQyxLQUFLO1FBQ25CLFFBQVEsRUFBRSxtQkFBbUI7UUFDN0IsS0FBSyxFQUFFLE9BQU87UUFDZCxJQUFJLEVBQUUsS0FBSztLQUNaO0NBQ0Y7O0FBRUQsTUFBWSxZQUFZO0lBQ3RCLEtBQUssR0FBQTtJQUNMLElBQUksR0FBQTtJQUNKLElBQUksR0FBQTtJQUNKLElBQUksR0FBQTtFQUNMIiwic291cmNlc0NvbnRlbnQiOlsiZXhwb3J0IGVudW0gQWN0aW9uIHtcclxuICBTQVZFLFxyXG4gIFJFU1RPUkUsXHJcbiAgRVhDRUwsXHJcbiAgUERGLFxyXG4gIEVESVQsXHJcbiAgVklTSUJJTFRZLFxyXG4gIFJFRlJFU0hcclxufVxyXG5cclxuZXhwb3J0IGNvbnN0IGdyaWRhY3Rpb24gPSBbXHJcbiAge1xyXG4gICAgdmFsdWU6IEFjdGlvbi5TQVZFLFxyXG4gICAgaWNvbk5hbWU6ICdzYXZlJyxcclxuICAgIGxhYmVsOiAnc2F2ZScsXHJcbiAgICBoaWRlOiB0cnVlXHJcbiAgfSxcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLkVESVQsXHJcbiAgICBpY29uTmFtZTogJ2NyZWF0ZScsXHJcbiAgICBsYWJlbDogJ2VkaXQnLFxyXG4gICAgaGlkZTogdHJ1ZVxyXG4gIH0sXHJcbiAge1xyXG4gICAgdmFsdWU6IEFjdGlvbi5SRVNUT1JFLFxyXG4gICAgaWNvbk5hbWU6ICdyZXN0b3JlJyxcclxuICAgIGxhYmVsOiAncmVsb2FkJyxcclxuICAgIGhpZGU6IHRydWVcclxuICB9LFxyXG4gIHtcclxuICAgIHZhbHVlOiBBY3Rpb24uVklTSUJJTFRZLFxyXG4gICAgaWNvbk5hbWU6ICdyZW1vdmVfcmVkX2V5ZScsXHJcbiAgICBsYWJlbDogJ2hpZGVzaG93JyxcclxuICAgIGhpZGU6IHRydWVcclxuICB9LFxyXG4gIHtcclxuICAgIHZhbHVlOiBBY3Rpb24uUERGLFxyXG4gICAgaWNvbk5hbWU6ICdwaWN0dXJlX2FzX3BkZicsXHJcbiAgICBsYWJlbDogJ3BkZicsXHJcbiAgICBoaWRlOiBmYWxzZVxyXG4gIH0sXHJcbiAge1xyXG4gICAgdmFsdWU6IEFjdGlvbi5FWENFTCxcclxuICAgIGljb25OYW1lOiAnaW5zZXJ0X2RyaXZlX2ZpbGUnLFxyXG4gICAgbGFiZWw6ICdleGNlbCcsXHJcbiAgICBoaWRlOiBmYWxzZVxyXG4gIH0sXHJcbl07XHJcblxyXG5leHBvcnQgZW51bSBQYWdpbmdBY3Rpb24ge1xyXG4gIEZpcnN0LFxyXG4gIE5leHQsXHJcbiAgUHJldixcclxuICBMYXN0XHJcbn1cclxuXHJcblxyXG4iXX0=