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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNvbHVtbi1kZWYuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1yZXN1bHRhYmxlL2RpcmVjdGl2ZXMvZHhjLWNvbHVtbi1kZWYuZGlyZWN0aXZlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQUUsWUFBWSxFQUFFLE1BQU0sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDakYsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLDBCQUEwQixDQUFDO0FBQ3RELE9BQU8sRUFBQyxtQkFBbUIsRUFBQyxNQUFNLGFBQWEsQ0FBQztBQUNoRCxPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQzs7Ozs7O0FBTzlELE1BQU0sZ0JBQWdCO0NBQUc7O01BQ25CLGlCQUFpQixHQUNuQixnQkFBZ0I7Ozs7O0FBU3BCLE1BQU0sT0FBTyxZQUFhLFNBQVEsaUJBQWlCOzs7O0lBNEJqRCxZQUE0RCxNQUFZO1FBQ3RFLEtBQUssRUFBRSxDQUFDO1FBRGtELFdBQU0sR0FBTixNQUFNLENBQU07SUFFeEUsQ0FBQzs7Ozs7SUE1QkQsSUFDSSxJQUFJO1FBQ04sT0FBTyxJQUFJLENBQUMsS0FBSyxDQUFDO0lBQ3BCLENBQUM7Ozs7O0lBQ0QsSUFBSSxJQUFJLENBQUMsSUFBWTtRQUNuQiwwRkFBMEY7UUFDMUYsdUZBQXVGO1FBQ3ZGLElBQUksSUFBSSxFQUFFO1lBQ1IsSUFBSSxDQUFDLEtBQUssR0FBRyxJQUFJLENBQUM7U0FDbkI7SUFDSCxDQUFDOzs7O0lBR0QsSUFDSSxVQUFVLEtBQWMsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLENBQUMsQ0FBQzs7Ozs7SUFDdEQsSUFBSSxVQUFVLENBQUMsS0FBYztRQUMzQixJQUFJLEtBQUssRUFBRTtZQUNULElBQUksQ0FBQyxXQUFXLEdBQUcscUJBQXFCLENBQUMsS0FBSyxDQUFDLENBQUM7U0FDakQ7O1lBQ0ksSUFBSSxDQUFDLFdBQVcsR0FBRyxLQUFLLENBQUM7SUFDaEMsQ0FBQzs7O1lBekJGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsZ0JBQWdCO2FBQzNCOzs7OzRDQTZCYyxNQUFNLFNBQUMsbUJBQW1CLGNBQUcsUUFBUTs7O21CQTFCakQsS0FBSyxTQUFDLGNBQWM7eUJBYXBCLEtBQUssU0FBQyxZQUFZO21CQVdsQixZQUFZLFNBQUMsVUFBVSxFQUFFLEVBQUUsTUFBTSxFQUFDLElBQUksRUFBRTs7OztJQWJ6Qyw2QkFBYzs7SUFVZCxtQ0FBcUI7Ozs7O0lBR3JCLDRCQUE0RDs7SUFFaEQsOEJBQTREIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgRGlyZWN0aXZlLCBJbnB1dCwgQ29udGVudENoaWxkLCBJbmplY3QsIE9wdGlvbmFsIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IER4Y0NlbGxEZWYgfSBmcm9tICcuL2R4Yy1jZWxsLWRlZi5kaXJlY3RpdmUnO1xyXG5pbXBvcnQge0RYQ19SRVNVTFRTRVRfVEFCTEV9IGZyb20gJy4vLi4vdG9rZW5zJztcclxuaW1wb3J0IHsgY29lcmNlQm9vbGVhblByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuXHJcbi8qKiBCYXNlIGludGVyZmFjZSBmb3IgYSBjZWxsIGRlZmluaXRpb24uIENhcHR1cmVzIGEgY29sdW1uJ3MgY2VsbCB0ZW1wbGF0ZSBkZWZpbml0aW9uLiAqL1xyXG5cclxuXHJcbi8vIEJvaWxlcnBsYXRlIGZvciBhcHBseWluZyBtaXhpbnMgdG8gQ2RrQ29sdW1uRGVmLlxyXG4vKiogQGRvY3MtcHJpdmF0ZSAqL1xyXG5jbGFzcyBEeGNDb2x1bW5EZWZCYXNlIHt9XHJcbmNvbnN0IF9EeGNDb2x1bW5EZWZCYXNlOiB0eXBlb2YgRHhjQ29sdW1uRGVmQmFzZSA9XHJcbiAgICBEeGNDb2x1bW5EZWZCYXNlO1xyXG5cclxuLyoqXHJcbiAqIENvbHVtbiBkZWZpbml0aW9uIGZvciB0aGUgQ0RLIHRhYmxlLlxyXG4gKiBEZWZpbmVzIGEgc2V0IG9mIGNlbGxzIGF2YWlsYWJsZSBmb3IgYSB0YWJsZSBjb2x1bW4uXHJcbiAqL1xyXG5ARGlyZWN0aXZlKHtcclxuICBzZWxlY3RvcjogJ1tkeGNDb2x1bW5EZWZdJ1xyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjQ29sdW1uRGVmIGV4dGVuZHMgX0R4Y0NvbHVtbkRlZkJhc2Uge1xyXG4gIC8qKiBVbmlxdWUgbmFtZSBmb3IgdGhpcyBjb2x1bW4uICovXHJcbiAgQElucHV0KCdkeGNDb2x1bW5EZWYnKVxyXG4gIGdldCBuYW1lKCk6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdGhpcy5fbmFtZTtcclxuICB9XHJcbiAgc2V0IG5hbWUobmFtZTogc3RyaW5nKSB7XHJcbiAgICAvLyBJZiB0aGUgZGlyZWN0aXZlIGlzIHNldCB3aXRob3V0IGEgbmFtZSAodXBkYXRlZCBwcm9ncmFtYXRpY2FsbHkpLCB0aGVuIHRoaXMgc2V0dGVyIHdpbGxcclxuICAgIC8vIHRyaWdnZXIgd2l0aCBhbiBlbXB0eSBzdHJpbmcgYW5kIHNob3VsZCBub3Qgb3ZlcndyaXRlIHRoZSBwcm9ncmFtYXRpY2FsbHkgc2V0IHZhbHVlLlxyXG4gICAgaWYgKG5hbWUpIHtcclxuICAgICAgdGhpcy5fbmFtZSA9IG5hbWU7XHJcbiAgICB9XHJcbiAgfVxyXG4gIF9uYW1lOiBzdHJpbmc7XHJcblxyXG4gIEBJbnB1dCgnaXNTb3J0YWJsZScpXHJcbiAgZ2V0IGlzU29ydGFibGUoKTogYm9vbGVhbiB7IHJldHVybiB0aGlzLl9pc1NvcnRhYmxlOyB9XHJcbiAgc2V0IGlzU29ydGFibGUodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIGlmICh2YWx1ZSkge1xyXG4gICAgICB0aGlzLl9pc1NvcnRhYmxlID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICAgIH1cclxuICAgIGVsc2UgdGhpcy5faXNTb3J0YWJsZSA9IGZhbHNlO1xyXG4gIH1cclxuICBfaXNTb3J0YWJsZTogYm9vbGVhbjtcclxuXHJcbiAgLyoqIEBkb2NzLXByaXZhdGUgKi9cclxuICBAQ29udGVudENoaWxkKER4Y0NlbGxEZWYsIHsgc3RhdGljOnRydWUgfSkgY2VsbDogRHhjQ2VsbERlZjtcclxuXHJcbiAgY29uc3RydWN0b3IoQEluamVjdChEWENfUkVTVUxUU0VUX1RBQkxFKSBAT3B0aW9uYWwoKSBwdWJsaWMgX3RhYmxlPzogYW55KSB7XHJcbiAgICBzdXBlcigpO1xyXG4gIH1cclxufVxyXG4iXX0=