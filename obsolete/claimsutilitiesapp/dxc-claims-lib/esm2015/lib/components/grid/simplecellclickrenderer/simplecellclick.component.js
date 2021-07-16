/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/simplecellclickrenderer/simplecellclick.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component } from '@angular/core';
export class SimplecellclickComponent {
    constructor() { }
    /**
     * @param {?} params
     * @return {?}
     */
    agInit(params) {
        this.params = params;
        this.cellValue = params.value;
        this.params.context.componentParent.gridEventCall(this.params.colDef, this.params.data, 'click');
    }
    /**
     * @return {?}
     */
    getValue() {
        return this.cellValue;
    }
    /**
     * @return {?}
     */
    getGui() {
        return document.createElement('div');
    }
    /**
     * @return {?}
     */
    destroy() {
    }
}
SimplecellclickComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-simplecellclick',
                template: "\r\n",
                styles: [""]
            }] }
];
/** @nocollapse */
SimplecellclickComponent.ctorParameters = () => [];
if (false) {
    /** @type {?} */
    SimplecellclickComponent.prototype.params;
    /**
     * @type {?}
     * @private
     */
    SimplecellclickComponent.prototype.cellValue;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2ltcGxlY2VsbGNsaWNrLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9zaW1wbGVjZWxsY2xpY2tyZW5kZXJlci9zaW1wbGVjZWxsY2xpY2suY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBVSxNQUFNLGVBQWUsQ0FBQztBQU9sRCxNQUFNLE9BQU8sd0JBQXdCO0lBRW5DLGdCQUFnQixDQUFDOzs7OztJQUtqQixNQUFNLENBQUMsTUFBVztRQUNkLElBQUksQ0FBQyxNQUFNLEdBQUcsTUFBTSxDQUFDO1FBQ3JCLElBQUksQ0FBQyxTQUFTLEdBQUcsTUFBTSxDQUFDLEtBQUssQ0FBQztRQUM5QixJQUFJLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxlQUFlLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsTUFBTSxFQUFFLElBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxFQUFFLE9BQU8sQ0FBQyxDQUFDO0lBQ3JHLENBQUM7Ozs7SUFFRCxRQUFRO1FBQ04sT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDO0lBQ3hCLENBQUM7Ozs7SUFFRCxNQUFNO1FBQ0osT0FBUSxRQUFRLENBQUMsYUFBYSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3hDLENBQUM7Ozs7SUFFRCxPQUFPO0lBQ1AsQ0FBQzs7O1lBM0JGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsNEJBQTRCO2dCQUN0QyxnQkFBK0M7O2FBRWhEOzs7Ozs7SUFLQywwQ0FBbUI7Ozs7O0lBQ25CLDZDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IElDZWxsRWRpdG9yQ29tcCB9IGZyb20gJ2FnLWdyaWQtY29tbXVuaXR5JztcclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLXNpbXBsZWNlbGxjbGljaycsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3NpbXBsZWNlbGxjbGljay5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vc2ltcGxlY2VsbGNsaWNrLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIFNpbXBsZWNlbGxjbGlja0NvbXBvbmVudCBpbXBsZW1lbnRzIElDZWxsRWRpdG9yQ29tcCB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcbiBcclxuICBwdWJsaWMgcGFyYW1zOiBhbnk7XHJcbiAgcHJpdmF0ZSBjZWxsVmFsdWU6IGFueTtcclxuXHJcbiAgYWdJbml0KHBhcmFtczogYW55KTogdm9pZCB7XHJcbiAgICAgIHRoaXMucGFyYW1zID0gcGFyYW1zO1xyXG4gICAgICB0aGlzLmNlbGxWYWx1ZSA9IHBhcmFtcy52YWx1ZTtcclxuICAgICAgdGhpcy5wYXJhbXMuY29udGV4dC5jb21wb25lbnRQYXJlbnQuZ3JpZEV2ZW50Q2FsbCh0aGlzLnBhcmFtcy5jb2xEZWYsIHRoaXMucGFyYW1zLmRhdGEsICdjbGljaycpO1xyXG4gIH1cclxuXHJcbiAgZ2V0VmFsdWUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5jZWxsVmFsdWU7XHJcbiAgfVxyXG5cclxuICBnZXRHdWkoKTogSFRNTEVsZW1lbnQge1xyXG4gICAgcmV0dXJuICBkb2N1bWVudC5jcmVhdGVFbGVtZW50KCdkaXYnKTtcclxuICB9XHJcblxyXG4gIGRlc3Ryb3k/KCk6IHZvaWQge1xyXG4gIH1cclxuXHJcblxyXG59XHJcbiJdfQ==