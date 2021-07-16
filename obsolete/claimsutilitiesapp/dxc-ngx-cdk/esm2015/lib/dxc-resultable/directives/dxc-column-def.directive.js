/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/directives/dxc-column-def.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Directive, Input, ContentChild, Inject, Optional } from '@angular/core';
import { DxcCellDef } from './dxc-cell-def.directive';
import { DXC_RESULTSET_TABLE } from './../tokens';
import { coerceBooleanProperty } from '@angular/cdk/coercion';
/** Base interface for a cell definition. Captures a column's cell template definition. */
// Boilerplate for applying mixins to CdkColumnDef.
/**
 * \@docs-private
 */
class DxcColumnDefBase {
}
/** @type {?} */
const _DxcColumnDefBase = DxcColumnDefBase;
/**
 * Column definition for the CDK table.
 * Defines a set of cells available for a table column.
 */
export class DxcColumnDef extends _DxcColumnDefBase {
    /**
     * @param {?=} _table
     */
    constructor(_table) {
        super();
        this._table = _table;
    }
    /**
     * Unique name for this column.
     * @return {?}
     */
    get name() {
        return this._name;
    }
    /**
     * @param {?} name
     * @return {?}
     */
    set name(name) {
        // If the directive is set without a name (updated programatically), then this setter will
        // trigger with an empty string and should not overwrite the programatically set value.
        if (name) {
            this._name = name;
        }
    }
    /**
     * @return {?}
     */
    get isSortable() { return this._isSortable; }
    /**
     * @param {?} value
     * @return {?}
     */
    set isSortable(value) {
        if (value) {
            this._isSortable = coerceBooleanProperty(value);
        }
        else
            this._isSortable = false;
    }
}
DxcColumnDef.decorators = [
    { type: Directive, args: [{
                selector: '[dxcColumnDef]'
            },] }
];
/** @nocollapse */
DxcColumnDef.ctorParameters = () => [
    { type: undefined, decorators: [{ type: Inject, args: [DXC_RESULTSET_TABLE,] }, { type: Optional }] }
];
DxcColumnDef.propDecorators = {
    name: [{ type: Input, args: ['dxcColumnDef',] }],
    isSortable: [{ type: Input, args: ['isSortable',] }],
    cell: [{ type: ContentChild, args: [DxcCellDef, { static: true },] }]
};
if (false) {
    /** @type {?} */
    DxcColumnDef.prototype._name;
    /** @type {?} */
    DxcColumnDef.prototype._isSortable;
    /**
     * \@docs-private
     * @type {?}
     */
    DxcColumnDef.prototype.cell;
    /** @type {?} */
    DxcColumnDef.prototype._table;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNvbHVtbi1kZWYuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXJlc3VsdGFibGUvZGlyZWN0aXZlcy9keGMtY29sdW1uLWRlZi5kaXJlY3RpdmUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxZQUFZLEVBQUUsTUFBTSxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUNqRixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sMEJBQTBCLENBQUM7QUFDdEQsT0FBTyxFQUFDLG1CQUFtQixFQUFDLE1BQU0sYUFBYSxDQUFDO0FBQ2hELE9BQU8sRUFBRSxxQkFBcUIsRUFBRSxNQUFNLHVCQUF1QixDQUFDOzs7Ozs7QUFPOUQsTUFBTSxnQkFBZ0I7Q0FBRzs7TUFDbkIsaUJBQWlCLEdBQ25CLGdCQUFnQjs7Ozs7QUFTcEIsTUFBTSxPQUFPLFlBQWEsU0FBUSxpQkFBaUI7Ozs7SUE0QmpELFlBQTRELE1BQVk7UUFDdEUsS0FBSyxFQUFFLENBQUM7UUFEa0QsV0FBTSxHQUFOLE1BQU0sQ0FBTTtJQUV4RSxDQUFDOzs7OztJQTVCRCxJQUNJLElBQUk7UUFDTixPQUFPLElBQUksQ0FBQyxLQUFLLENBQUM7SUFDcEIsQ0FBQzs7Ozs7SUFDRCxJQUFJLElBQUksQ0FBQyxJQUFZO1FBQ25CLDBGQUEwRjtRQUMxRix1RkFBdUY7UUFDdkYsSUFBSSxJQUFJLEVBQUU7WUFDUixJQUFJLENBQUMsS0FBSyxHQUFHLElBQUksQ0FBQztTQUNuQjtJQUNILENBQUM7Ozs7SUFHRCxJQUNJLFVBQVUsS0FBYyxPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsQ0FBQyxDQUFDOzs7OztJQUN0RCxJQUFJLFVBQVUsQ0FBQyxLQUFjO1FBQzNCLElBQUksS0FBSyxFQUFFO1lBQ1QsSUFBSSxDQUFDLFdBQVcsR0FBRyxxQkFBcUIsQ0FBQyxLQUFLLENBQUMsQ0FBQztTQUNqRDs7WUFDSSxJQUFJLENBQUMsV0FBVyxHQUFHLEtBQUssQ0FBQztJQUNoQyxDQUFDOzs7WUF6QkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxnQkFBZ0I7YUFDM0I7Ozs7NENBNkJjLE1BQU0sU0FBQyxtQkFBbUIsY0FBRyxRQUFROzs7bUJBMUJqRCxLQUFLLFNBQUMsY0FBYzt5QkFhcEIsS0FBSyxTQUFDLFlBQVk7bUJBV2xCLFlBQVksU0FBQyxVQUFVLEVBQUUsRUFBRSxNQUFNLEVBQUMsSUFBSSxFQUFFOzs7O0lBYnpDLDZCQUFjOztJQVVkLG1DQUFxQjs7Ozs7SUFHckIsNEJBQTREOztJQUVoRCw4QkFBNEQiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBEaXJlY3RpdmUsIElucHV0LCBDb250ZW50Q2hpbGQsIEluamVjdCwgT3B0aW9uYWwgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgRHhjQ2VsbERlZiB9IGZyb20gJy4vZHhjLWNlbGwtZGVmLmRpcmVjdGl2ZSc7XHJcbmltcG9ydCB7RFhDX1JFU1VMVFNFVF9UQUJMRX0gZnJvbSAnLi8uLi90b2tlbnMnO1xyXG5pbXBvcnQgeyBjb2VyY2VCb29sZWFuUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5cclxuLyoqIEJhc2UgaW50ZXJmYWNlIGZvciBhIGNlbGwgZGVmaW5pdGlvbi4gQ2FwdHVyZXMgYSBjb2x1bW4ncyBjZWxsIHRlbXBsYXRlIGRlZmluaXRpb24uICovXHJcblxyXG5cclxuLy8gQm9pbGVycGxhdGUgZm9yIGFwcGx5aW5nIG1peGlucyB0byBDZGtDb2x1bW5EZWYuXHJcbi8qKiBAZG9jcy1wcml2YXRlICovXHJcbmNsYXNzIER4Y0NvbHVtbkRlZkJhc2Uge31cclxuY29uc3QgX0R4Y0NvbHVtbkRlZkJhc2U6IHR5cGVvZiBEeGNDb2x1bW5EZWZCYXNlID1cclxuICAgIER4Y0NvbHVtbkRlZkJhc2U7XHJcblxyXG4vKipcclxuICogQ29sdW1uIGRlZmluaXRpb24gZm9yIHRoZSBDREsgdGFibGUuXHJcbiAqIERlZmluZXMgYSBzZXQgb2YgY2VsbHMgYXZhaWxhYmxlIGZvciBhIHRhYmxlIGNvbHVtbi5cclxuICovXHJcbkBEaXJlY3RpdmUoe1xyXG4gIHNlbGVjdG9yOiAnW2R4Y0NvbHVtbkRlZl0nXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNDb2x1bW5EZWYgZXh0ZW5kcyBfRHhjQ29sdW1uRGVmQmFzZSB7XHJcbiAgLyoqIFVuaXF1ZSBuYW1lIGZvciB0aGlzIGNvbHVtbi4gKi9cclxuICBASW5wdXQoJ2R4Y0NvbHVtbkRlZicpXHJcbiAgZ2V0IG5hbWUoKTogc3RyaW5nIHtcclxuICAgIHJldHVybiB0aGlzLl9uYW1lO1xyXG4gIH1cclxuICBzZXQgbmFtZShuYW1lOiBzdHJpbmcpIHtcclxuICAgIC8vIElmIHRoZSBkaXJlY3RpdmUgaXMgc2V0IHdpdGhvdXQgYSBuYW1lICh1cGRhdGVkIHByb2dyYW1hdGljYWxseSksIHRoZW4gdGhpcyBzZXR0ZXIgd2lsbFxyXG4gICAgLy8gdHJpZ2dlciB3aXRoIGFuIGVtcHR5IHN0cmluZyBhbmQgc2hvdWxkIG5vdCBvdmVyd3JpdGUgdGhlIHByb2dyYW1hdGljYWxseSBzZXQgdmFsdWUuXHJcbiAgICBpZiAobmFtZSkge1xyXG4gICAgICB0aGlzLl9uYW1lID0gbmFtZTtcclxuICAgIH1cclxuICB9XHJcbiAgX25hbWU6IHN0cmluZztcclxuXHJcbiAgQElucHV0KCdpc1NvcnRhYmxlJylcclxuICBnZXQgaXNTb3J0YWJsZSgpOiBib29sZWFuIHsgcmV0dXJuIHRoaXMuX2lzU29ydGFibGU7IH1cclxuICBzZXQgaXNTb3J0YWJsZSh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgaWYgKHZhbHVlKSB7XHJcbiAgICAgIHRoaXMuX2lzU29ydGFibGUgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gICAgfVxyXG4gICAgZWxzZSB0aGlzLl9pc1NvcnRhYmxlID0gZmFsc2U7XHJcbiAgfVxyXG4gIF9pc1NvcnRhYmxlOiBib29sZWFuO1xyXG5cclxuICAvKiogQGRvY3MtcHJpdmF0ZSAqL1xyXG4gIEBDb250ZW50Q2hpbGQoRHhjQ2VsbERlZiwgeyBzdGF0aWM6dHJ1ZSB9KSBjZWxsOiBEeGNDZWxsRGVmO1xyXG5cclxuICBjb25zdHJ1Y3RvcihASW5qZWN0KERYQ19SRVNVTFRTRVRfVEFCTEUpIEBPcHRpb25hbCgpIHB1YmxpYyBfdGFibGU/OiBhbnkpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG59XHJcbiJdfQ==