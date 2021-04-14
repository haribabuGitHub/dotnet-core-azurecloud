/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/list-search/list-search.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter } from '@angular/core';
var ListSearchComponent = /** @class */ (function () {
    function ListSearchComponent() {
        var _this = this;
        this.value = '';
        this.valueChange = new EventEmitter();
        this.onSearchChange = new EventEmitter();
        this.onChange = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            _this.onSearchChange.emit(_this.value);
            _this.valueChange.emit(_this.value);
        });
    }
    /**
     * @return {?}
     */
    ListSearchComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    ListSearchComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-list-search',
                    template: "<div class=\"home-content\">\r\n  <dxc-claims-textinput class=\"dropDownMenuInput\" [(value)]=\"value\" (onChange)=\"onChange($event)\"></dxc-claims-textinput>\r\n</div>\r\n",
                    styles: ["dxc-claims-textinput::ng-deep .mat-form-field-underline{width:0%!important}dxc-claims-textinput::ng-deep .mat-input-element{height:16px!important}.home-content .dropDownMenuListItemFocus{background:#f6f6f6;padding:7.5px 15px}.home-content .dropDownMenuListItem{padding:7.5px 15px}.home-content .dropDownMenuListItemTitle{font-size:14px;color:#333}.home-content .dropDownMenuListItemContent{font-size:12px;color:#666}.home-content .dropDownMenuInput{width:100%;border-radius:5px;font-size:13px;padding:7px 10px;-webkit-transition:.25s;transition:.25s;outline:0;border:1px solid #ccc}.home-content .dropDownMenuInput::-webkit-input-placeholder{color:#ccc}.home-content .dropDownMenuInput:-ms-input-placeholder{color:#ccc}.home-content .dropDownMenuInput::-moz-placeholder{color:#ccc;opacity:1}.home-content .dropDownMenuInput:-moz-placeholder{color:#ccc;opacity:1}.home-content .dropDownMenuInput:focus{border:1px solid #38d;box-shadow:0 0 8px rgba(51,136,221,.5)}"]
                }] }
    ];
    /** @nocollapse */
    ListSearchComponent.ctorParameters = function () { return []; };
    ListSearchComponent.propDecorators = {
        value: [{ type: Input }],
        valueChange: [{ type: Output }],
        onSearchChange: [{ type: Output }]
    };
    return ListSearchComponent;
}());
export { ListSearchComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibGlzdC1zZWFyY2guY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9saXN0LXNlYXJjaC9saXN0LXNlYXJjaC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBVSxNQUFNLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBRS9FO0lBV0U7UUFBQSxpQkFBaUI7UUFMUixVQUFLLEdBQUcsRUFBRSxDQUFDO1FBQ1YsZ0JBQVcsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBRXpDLG1CQUFjLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQU90RCxhQUFROzs7O1FBQUcsVUFBQyxLQUFLO1lBQ2YsS0FBSSxDQUFDLGNBQWMsQ0FBQyxJQUFJLENBQUMsS0FBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1lBQ3JDLEtBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLEtBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUNwQyxDQUFDLEVBQUE7SUFSZSxDQUFDOzs7O0lBRWpCLHNDQUFROzs7SUFBUjtJQUNBLENBQUM7O2dCQWRGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsd0JBQXdCO29CQUNsQyx5TEFBMkM7O2lCQUU1Qzs7Ozs7d0JBRUUsS0FBSzs4QkFDTCxNQUFNO2lDQUVOLE1BQU07O0lBWVQsMEJBQUM7Q0FBQSxBQXJCRCxJQXFCQztTQWhCWSxtQkFBbUI7OztJQUM5QixvQ0FBb0I7O0lBQ3BCLDBDQUFtRDs7SUFFbkQsNkNBQXNEOztJQU90RCx1Q0FHQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgSW5wdXQsIE9uSW5pdCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1saXN0LXNlYXJjaCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2xpc3Qtc2VhcmNoLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9saXN0LXNlYXJjaC5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBMaXN0U2VhcmNoQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSB2YWx1ZSA9ICcnO1xyXG4gIEBPdXRwdXQoKSB2YWx1ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG5cclxuICBAT3V0cHV0KCkgb25TZWFyY2hDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxuICBvbkNoYW5nZSA9IChldmVudCkgPT4ge1xyXG4gICAgdGhpcy5vblNlYXJjaENoYW5nZS5lbWl0KHRoaXMudmFsdWUpO1xyXG4gICAgdGhpcy52YWx1ZUNoYW5nZS5lbWl0KHRoaXMudmFsdWUpO1xyXG4gIH1cclxuXHJcbn1cclxuIl19