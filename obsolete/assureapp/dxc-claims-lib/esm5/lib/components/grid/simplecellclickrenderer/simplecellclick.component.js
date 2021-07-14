/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/simplecellclickrenderer/simplecellclick.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component } from '@angular/core';
var SimplecellclickComponent = /** @class */ (function () {
    function SimplecellclickComponent() {
    }
    /**
     * @param {?} params
     * @return {?}
     */
    SimplecellclickComponent.prototype.agInit = /**
     * @param {?} params
     * @return {?}
     */
    function (params) {
        this.params = params;
        this.cellValue = params.value;
        this.params.context.componentParent.gridEventCall(this.params.colDef, this.params.data, 'click');
    };
    /**
     * @return {?}
     */
    SimplecellclickComponent.prototype.getValue = /**
     * @return {?}
     */
    function () {
        return this.cellValue;
    };
    /**
     * @return {?}
     */
    SimplecellclickComponent.prototype.getGui = /**
     * @return {?}
     */
    function () {
        return document.createElement('div');
    };
    /**
     * @return {?}
     */
    SimplecellclickComponent.prototype.destroy = /**
     * @return {?}
     */
    function () {
    };
    SimplecellclickComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-simplecellclick',
                    template: "\r\n",
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    SimplecellclickComponent.ctorParameters = function () { return []; };
    return SimplecellclickComponent;
}());
export { SimplecellclickComponent };
if (false) {
    /** @type {?} */
    SimplecellclickComponent.prototype.params;
    /**
     * @type {?}
     * @private
     */
    SimplecellclickComponent.prototype.cellValue;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2ltcGxlY2VsbGNsaWNrLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9zaW1wbGVjZWxsY2xpY2tyZW5kZXJlci9zaW1wbGVjZWxsY2xpY2suY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBVSxNQUFNLGVBQWUsQ0FBQztBQUVsRDtJQU9FO0lBQWdCLENBQUM7Ozs7O0lBS2pCLHlDQUFNOzs7O0lBQU4sVUFBTyxNQUFXO1FBQ2QsSUFBSSxDQUFDLE1BQU0sR0FBRyxNQUFNLENBQUM7UUFDckIsSUFBSSxDQUFDLFNBQVMsR0FBRyxNQUFNLENBQUMsS0FBSyxDQUFDO1FBQzlCLElBQUksQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLGVBQWUsQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxNQUFNLEVBQUUsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLEVBQUUsT0FBTyxDQUFDLENBQUM7SUFDckcsQ0FBQzs7OztJQUVELDJDQUFROzs7SUFBUjtRQUNFLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQztJQUN4QixDQUFDOzs7O0lBRUQseUNBQU07OztJQUFOO1FBQ0UsT0FBUSxRQUFRLENBQUMsYUFBYSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3hDLENBQUM7Ozs7SUFFRCwwQ0FBTzs7O0lBQVA7SUFDQSxDQUFDOztnQkEzQkYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSw0QkFBNEI7b0JBQ3RDLGdCQUErQzs7aUJBRWhEOzs7O0lBMEJELCtCQUFDO0NBQUEsQUE5QkQsSUE4QkM7U0F6Qlksd0JBQXdCOzs7SUFJbkMsMENBQW1COzs7OztJQUNuQiw2Q0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBJQ2VsbEVkaXRvckNvbXAgfSBmcm9tICdhZy1ncmlkLWNvbW11bml0eSc7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1zaW1wbGVjZWxsY2xpY2snLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9zaW1wbGVjZWxsY2xpY2suY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3NpbXBsZWNlbGxjbGljay5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTaW1wbGVjZWxsY2xpY2tDb21wb25lbnQgaW1wbGVtZW50cyBJQ2VsbEVkaXRvckNvbXAge1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG4gXHJcbiAgcHVibGljIHBhcmFtczogYW55O1xyXG4gIHByaXZhdGUgY2VsbFZhbHVlOiBhbnk7XHJcblxyXG4gIGFnSW5pdChwYXJhbXM6IGFueSk6IHZvaWQge1xyXG4gICAgICB0aGlzLnBhcmFtcyA9IHBhcmFtcztcclxuICAgICAgdGhpcy5jZWxsVmFsdWUgPSBwYXJhbXMudmFsdWU7XHJcbiAgICAgIHRoaXMucGFyYW1zLmNvbnRleHQuY29tcG9uZW50UGFyZW50LmdyaWRFdmVudENhbGwodGhpcy5wYXJhbXMuY29sRGVmLCB0aGlzLnBhcmFtcy5kYXRhLCAnY2xpY2snKTtcclxuICB9XHJcblxyXG4gIGdldFZhbHVlKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuY2VsbFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgZ2V0R3VpKCk6IEhUTUxFbGVtZW50IHtcclxuICAgIHJldHVybiAgZG9jdW1lbnQuY3JlYXRlRWxlbWVudCgnZGl2Jyk7XHJcbiAgfVxyXG5cclxuICBkZXN0cm95PygpOiB2b2lkIHtcclxuICB9XHJcblxyXG5cclxufVxyXG4iXX0=