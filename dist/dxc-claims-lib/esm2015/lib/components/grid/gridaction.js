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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZGFjdGlvbi5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9ncmlkYWN0aW9uLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE1BQVksTUFBTTtJQUNoQixJQUFJLEdBQUE7SUFDSixPQUFPLEdBQUE7SUFDUCxLQUFLLEdBQUE7SUFDTCxHQUFHLEdBQUE7SUFDSCxJQUFJLEdBQUE7SUFDSixTQUFTLEdBQUE7SUFDVCxPQUFPLEdBQUE7RUFDUjs7Ozs7Ozs7OztBQUVELE1BQU0sT0FBTyxVQUFVLEdBQUc7SUFDeEI7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLElBQUk7UUFDbEIsUUFBUSxFQUFFLE1BQU07UUFDaEIsS0FBSyxFQUFFLE1BQU07UUFDYixJQUFJLEVBQUUsSUFBSTtLQUNYO0lBQ0Q7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLElBQUk7UUFDbEIsUUFBUSxFQUFFLFFBQVE7UUFDbEIsS0FBSyxFQUFFLE1BQU07UUFDYixJQUFJLEVBQUUsSUFBSTtLQUNYO0lBQ0Q7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLE9BQU87UUFDckIsUUFBUSxFQUFFLFNBQVM7UUFDbkIsS0FBSyxFQUFFLFFBQVE7UUFDZixJQUFJLEVBQUUsSUFBSTtRQUNWLElBQUksRUFBRSxZQUFZO0tBQ25CO0lBQ0Q7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLFNBQVM7UUFDdkIsUUFBUSxFQUFFLGdCQUFnQjtRQUMxQixLQUFLLEVBQUUsVUFBVTtRQUNqQixJQUFJLEVBQUUsSUFBSTtLQUNYO0lBQ0Q7UUFDRSxLQUFLLEVBQUUsTUFBTSxDQUFDLEdBQUc7UUFDakIsUUFBUSxFQUFFLGdCQUFnQjtRQUMxQixLQUFLLEVBQUUsS0FBSztRQUNaLElBQUksRUFBRSxLQUFLO1FBQ1gsSUFBSSxFQUFFLFFBQVE7S0FDZjtJQUNEO1FBQ0UsS0FBSyxFQUFFLE1BQU0sQ0FBQyxLQUFLO1FBQ25CLFFBQVEsRUFBRSxtQkFBbUI7UUFDN0IsS0FBSyxFQUFFLE9BQU87UUFDZCxJQUFJLEVBQUUsS0FBSztRQUNYLElBQUksRUFBRSxVQUFVO0tBQ2pCO0NBQ0Y7O0FBRUQsTUFBWSxZQUFZO0lBQ3RCLEtBQUssR0FBQTtJQUNMLElBQUksR0FBQTtJQUNKLElBQUksR0FBQTtJQUNKLElBQUksR0FBQTtFQUNMIiwic291cmNlc0NvbnRlbnQiOlsiZXhwb3J0IGVudW0gQWN0aW9uIHtcclxuICBTQVZFLFxyXG4gIFJFU1RPUkUsXHJcbiAgRVhDRUwsXHJcbiAgUERGLFxyXG4gIEVESVQsXHJcbiAgVklTSUJJTFRZLFxyXG4gIFJFRlJFU0hcclxufVxyXG5cclxuZXhwb3J0IGNvbnN0IGdyaWRhY3Rpb24gPSBbXHJcbiAge1xyXG4gICAgdmFsdWU6IEFjdGlvbi5TQVZFLFxyXG4gICAgaWNvbk5hbWU6ICdzYXZlJyxcclxuICAgIGxhYmVsOiAnc2F2ZScsXHJcbiAgICBoaWRlOiB0cnVlXHJcbiAgfSxcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLkVESVQsXHJcbiAgICBpY29uTmFtZTogJ2NyZWF0ZScsXHJcbiAgICBsYWJlbDogJ2VkaXQnLFxyXG4gICAgaGlkZTogdHJ1ZVxyXG4gIH0sXHJcbiAge1xyXG4gICAgdmFsdWU6IEFjdGlvbi5SRVNUT1JFLFxyXG4gICAgaWNvbk5hbWU6ICdyZXN0b3JlJyxcclxuICAgIGxhYmVsOiAnUmVsb2FkJyxcclxuICAgIGhpZGU6IHRydWUsXHJcbiAgICBuYW1lOiAndGx0cmVmcmVzaCcsXHJcbiAgfSxcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLlZJU0lCSUxUWSxcclxuICAgIGljb25OYW1lOiAncmVtb3ZlX3JlZF9leWUnLFxyXG4gICAgbGFiZWw6ICdoaWRlc2hvdycsXHJcbiAgICBoaWRlOiB0cnVlXHJcbiAgfSxcclxuICB7XHJcbiAgICB2YWx1ZTogQWN0aW9uLlBERixcclxuICAgIGljb25OYW1lOiAncGljdHVyZV9hc19wZGYnLFxyXG4gICAgbGFiZWw6ICdQREYnLFxyXG4gICAgaGlkZTogZmFsc2UsXHJcbiAgICBuYW1lOiAnbGJscGRmJ1xyXG4gIH0sXHJcbiAge1xyXG4gICAgdmFsdWU6IEFjdGlvbi5FWENFTCxcclxuICAgIGljb25OYW1lOiAnaW5zZXJ0X2RyaXZlX2ZpbGUnLFxyXG4gICAgbGFiZWw6ICdFeGNlbCcsXHJcbiAgICBoaWRlOiBmYWxzZSxcclxuICAgIG5hbWU6ICdsYmxleGNlbCdcclxuICB9LFxyXG5dO1xyXG5cclxuZXhwb3J0IGVudW0gUGFnaW5nQWN0aW9uIHtcclxuICBGaXJzdCxcclxuICBOZXh0LFxyXG4gIFByZXYsXHJcbiAgTGFzdFxyXG59XHJcblxyXG5cclxuIl19