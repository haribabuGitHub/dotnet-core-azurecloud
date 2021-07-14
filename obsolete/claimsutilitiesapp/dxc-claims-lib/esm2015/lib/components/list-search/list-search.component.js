/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/list-search/list-search.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter } from '@angular/core';
export class ListSearchComponent {
    constructor() {
        this.value = '';
        this.valueChange = new EventEmitter();
        this.onSearchChange = new EventEmitter();
        this.onChange = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            this.onSearchChange.emit(this.value);
            this.valueChange.emit(this.value);
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
}
ListSearchComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-list-search',
                template: "<div class=\"home-content\">\r\n  <dxc-claims-textinput class=\"dropDownMenuInput\" [(value)]=\"value\" (onChange)=\"onChange($event)\"></dxc-claims-textinput>\r\n</div>\r\n",
                styles: ["dxc-claims-textinput::ng-deep .mat-form-field-underline{width:0%!important}dxc-claims-textinput::ng-deep .mat-input-element{height:16px!important}.home-content .dropDownMenuListItemFocus{background:#f6f6f6;padding:7.5px 15px}.home-content .dropDownMenuListItem{padding:7.5px 15px}.home-content .dropDownMenuListItemTitle{font-size:14px;color:#333}.home-content .dropDownMenuListItemContent{font-size:12px;color:#666}.home-content .dropDownMenuInput{width:100%;border-radius:5px;font-size:13px;padding:7px 10px;-webkit-transition:.25s;transition:.25s;outline:0;border:1px solid #ccc}.home-content .dropDownMenuInput::-webkit-input-placeholder{color:#ccc}.home-content .dropDownMenuInput:-ms-input-placeholder{color:#ccc}.home-content .dropDownMenuInput::-moz-placeholder{color:#ccc;opacity:1}.home-content .dropDownMenuInput:-moz-placeholder{color:#ccc;opacity:1}.home-content .dropDownMenuInput:focus{border:1px solid #38d;box-shadow:0 0 8px rgba(51,136,221,.5)}"]
            }] }
];
/** @nocollapse */
ListSearchComponent.ctorParameters = () => [];
ListSearchComponent.propDecorators = {
    value: [{ type: Input }],
    valueChange: [{ type: Output }],
    onSearchChange: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    ListSearchComponent.prototype.value;
    /** @type {?} */
    ListSearchComponent.prototype.valueChange;
    /** @type {?} */
    ListSearchComponent.prototype.onSearchChange;
    /** @type {?} */
    ListSearchComponent.prototype.onChange;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibGlzdC1zZWFyY2guY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9saXN0LXNlYXJjaC9saXN0LXNlYXJjaC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBVSxNQUFNLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBTy9FLE1BQU0sT0FBTyxtQkFBbUI7SUFNOUI7UUFMUyxVQUFLLEdBQUcsRUFBRSxDQUFDO1FBQ1YsZ0JBQVcsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBRXpDLG1CQUFjLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQU90RCxhQUFROzs7O1FBQUcsQ0FBQyxLQUFLLEVBQUUsRUFBRTtZQUNuQixJQUFJLENBQUMsY0FBYyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7WUFDckMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQ3BDLENBQUMsRUFBQTtJQVJlLENBQUM7Ozs7SUFFakIsUUFBUTtJQUNSLENBQUM7OztZQWRGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsd0JBQXdCO2dCQUNsQyx5TEFBMkM7O2FBRTVDOzs7OztvQkFFRSxLQUFLOzBCQUNMLE1BQU07NkJBRU4sTUFBTTs7OztJQUhQLG9DQUFvQjs7SUFDcEIsMENBQW1EOztJQUVuRCw2Q0FBc0Q7O0lBT3RELHVDQUdDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBJbnB1dCwgT25Jbml0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWxpc3Qtc2VhcmNoJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vbGlzdC1zZWFyY2guY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2xpc3Qtc2VhcmNoLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIExpc3RTZWFyY2hDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIHZhbHVlID0gJyc7XHJcbiAgQE91dHB1dCgpIHZhbHVlQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcblxyXG4gIEBPdXRwdXQoKSBvblNlYXJjaENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIG9uQ2hhbmdlID0gKGV2ZW50KSA9PiB7XHJcbiAgICB0aGlzLm9uU2VhcmNoQ2hhbmdlLmVtaXQodGhpcy52YWx1ZSk7XHJcbiAgICB0aGlzLnZhbHVlQ2hhbmdlLmVtaXQodGhpcy52YWx1ZSk7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=