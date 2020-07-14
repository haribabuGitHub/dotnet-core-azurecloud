/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/directives/dxc-column-def.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Directive, Input, ContentChild, Inject, Optional } from '@angular/core';
import { DxcCellDef } from './dxc-cell-def.directive';
import { DXC_RESULTSET_TABLE } from './../tokens';
import { coerceBooleanProperty } from '@angular/cdk/coercion';
/** Base interface for a cell definition. Captures a column's cell template definition. */
// Boilerplate for applying mixins to CdkColumnDef.
/**
 * \@docs-private
 */
var /** Base interface for a cell definition. Captures a column's cell template definition. */
// Boilerplate for applying mixins to CdkColumnDef.
/**
 * \@docs-private
 */
DxcColumnDefBase = /** @class */ (function () {
    function DxcColumnDefBase() {
    }
    return DxcColumnDefBase;
}());
/** @type {?} */
var _DxcColumnDefBase = DxcColumnDefBase;
/**
 * Column definition for the CDK table.
 * Defines a set of cells available for a table column.
 */
var DxcColumnDef = /** @class */ (function (_super) {
    tslib_1.__extends(DxcColumnDef, _super);
    function DxcColumnDef(_table) {
        var _this = _super.call(this) || this;
        _this._table = _table;
        return _this;
    }
    Object.defineProperty(DxcColumnDef.prototype, "name", {
        /** Unique name for this column. */
        get: /**
         * Unique name for this column.
         * @return {?}
         */
        function () {
            return this._name;
        },
        set: /**
         * @param {?} name
         * @return {?}
         */
        function (name) {
            // If the directive is set without a name (updated programatically), then this setter will
            // trigger with an empty string and should not overwrite the programatically set value.
            if (name) {
                this._name = name;
            }
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(DxcColumnDef.prototype, "isSortable", {
        get: /**
         * @return {?}
         */
        function () { return this._isSortable; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            if (value) {
                this._isSortable = coerceBooleanProperty(value);
            }
            else
                this._isSortable = false;
        },
        enumerable: true,
        configurable: true
    });
    DxcColumnDef.decorators = [
        { type: Directive, args: [{
                    selector: '[dxcColumnDef]'
                },] }
    ];
    /** @nocollapse */
    DxcColumnDef.ctorParameters = function () { return [
        { type: undefined, decorators: [{ type: Inject, args: [DXC_RESULTSET_TABLE,] }, { type: Optional }] }
    ]; };
    DxcColumnDef.propDecorators = {
        name: [{ type: Input, args: ['dxcColumnDef',] }],
        isSortable: [{ type: Input, args: ['isSortable',] }],
        cell: [{ type: ContentChild, args: [DxcCellDef, { static: true },] }]
    };
    return DxcColumnDef;
}(_DxcColumnDefBase));
export { DxcColumnDef };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNvbHVtbi1kZWYuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1yZXN1bHRhYmxlL2RpcmVjdGl2ZXMvZHhjLWNvbHVtbi1kZWYuZGlyZWN0aXZlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLFlBQVksRUFBRSxNQUFNLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ2pGLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSwwQkFBMEIsQ0FBQztBQUN0RCxPQUFPLEVBQUMsbUJBQW1CLEVBQUMsTUFBTSxhQUFhLENBQUM7QUFDaEQsT0FBTyxFQUFFLHFCQUFxQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7Ozs7OztBQU85RDs7Ozs7O0lBQUE7SUFBd0IsQ0FBQztJQUFELHVCQUFDO0FBQUQsQ0FBQyxBQUF6QixJQUF5Qjs7SUFDbkIsaUJBQWlCLEdBQ25CLGdCQUFnQjs7Ozs7QUFNcEI7SUFHa0Msd0NBQWlCO0lBNEJqRCxzQkFBNEQsTUFBWTtRQUF4RSxZQUNFLGlCQUFPLFNBQ1I7UUFGMkQsWUFBTSxHQUFOLE1BQU0sQ0FBTTs7SUFFeEUsQ0FBQztJQTVCRCxzQkFDSSw4QkFBSTtRQUZSLG1DQUFtQzs7Ozs7UUFDbkM7WUFFRSxPQUFPLElBQUksQ0FBQyxLQUFLLENBQUM7UUFDcEIsQ0FBQzs7Ozs7UUFDRCxVQUFTLElBQVk7WUFDbkIsMEZBQTBGO1lBQzFGLHVGQUF1RjtZQUN2RixJQUFJLElBQUksRUFBRTtnQkFDUixJQUFJLENBQUMsS0FBSyxHQUFHLElBQUksQ0FBQzthQUNuQjtRQUNILENBQUM7OztPQVBBO0lBVUQsc0JBQ0ksb0NBQVU7Ozs7UUFEZCxjQUM0QixPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsQ0FBQyxDQUFDOzs7OztRQUN0RCxVQUFlLEtBQWM7WUFDM0IsSUFBSSxLQUFLLEVBQUU7Z0JBQ1QsSUFBSSxDQUFDLFdBQVcsR0FBRyxxQkFBcUIsQ0FBQyxLQUFLLENBQUMsQ0FBQzthQUNqRDs7Z0JBQ0ksSUFBSSxDQUFDLFdBQVcsR0FBRyxLQUFLLENBQUM7UUFDaEMsQ0FBQzs7O09BTnFEOztnQkFuQnZELFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsZ0JBQWdCO2lCQUMzQjs7OztnREE2QmMsTUFBTSxTQUFDLG1CQUFtQixjQUFHLFFBQVE7Ozt1QkExQmpELEtBQUssU0FBQyxjQUFjOzZCQWFwQixLQUFLLFNBQUMsWUFBWTt1QkFXbEIsWUFBWSxTQUFDLFVBQVUsRUFBRSxFQUFFLE1BQU0sRUFBQyxJQUFJLEVBQUU7O0lBSzNDLG1CQUFDO0NBQUEsQUFsQ0QsQ0FHa0MsaUJBQWlCLEdBK0JsRDtTQS9CWSxZQUFZOzs7SUFhdkIsNkJBQWM7O0lBVWQsbUNBQXFCOzs7OztJQUdyQiw0QkFBNEQ7O0lBRWhELDhCQUE0RCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IERpcmVjdGl2ZSwgSW5wdXQsIENvbnRlbnRDaGlsZCwgSW5qZWN0LCBPcHRpb25hbCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBEeGNDZWxsRGVmIH0gZnJvbSAnLi9keGMtY2VsbC1kZWYuZGlyZWN0aXZlJztcclxuaW1wb3J0IHtEWENfUkVTVUxUU0VUX1RBQkxFfSBmcm9tICcuLy4uL3Rva2Vucyc7XHJcbmltcG9ydCB7IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcblxyXG4vKiogQmFzZSBpbnRlcmZhY2UgZm9yIGEgY2VsbCBkZWZpbml0aW9uLiBDYXB0dXJlcyBhIGNvbHVtbidzIGNlbGwgdGVtcGxhdGUgZGVmaW5pdGlvbi4gKi9cclxuXHJcblxyXG4vLyBCb2lsZXJwbGF0ZSBmb3IgYXBwbHlpbmcgbWl4aW5zIHRvIENka0NvbHVtbkRlZi5cclxuLyoqIEBkb2NzLXByaXZhdGUgKi9cclxuY2xhc3MgRHhjQ29sdW1uRGVmQmFzZSB7fVxyXG5jb25zdCBfRHhjQ29sdW1uRGVmQmFzZTogdHlwZW9mIER4Y0NvbHVtbkRlZkJhc2UgPVxyXG4gICAgRHhjQ29sdW1uRGVmQmFzZTtcclxuXHJcbi8qKlxyXG4gKiBDb2x1bW4gZGVmaW5pdGlvbiBmb3IgdGhlIENESyB0YWJsZS5cclxuICogRGVmaW5lcyBhIHNldCBvZiBjZWxscyBhdmFpbGFibGUgZm9yIGEgdGFibGUgY29sdW1uLlxyXG4gKi9cclxuQERpcmVjdGl2ZSh7XHJcbiAgc2VsZWN0b3I6ICdbZHhjQ29sdW1uRGVmXSdcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0NvbHVtbkRlZiBleHRlbmRzIF9EeGNDb2x1bW5EZWZCYXNlIHtcclxuICAvKiogVW5pcXVlIG5hbWUgZm9yIHRoaXMgY29sdW1uLiAqL1xyXG4gIEBJbnB1dCgnZHhjQ29sdW1uRGVmJylcclxuICBnZXQgbmFtZSgpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHRoaXMuX25hbWU7XHJcbiAgfVxyXG4gIHNldCBuYW1lKG5hbWU6IHN0cmluZykge1xyXG4gICAgLy8gSWYgdGhlIGRpcmVjdGl2ZSBpcyBzZXQgd2l0aG91dCBhIG5hbWUgKHVwZGF0ZWQgcHJvZ3JhbWF0aWNhbGx5KSwgdGhlbiB0aGlzIHNldHRlciB3aWxsXHJcbiAgICAvLyB0cmlnZ2VyIHdpdGggYW4gZW1wdHkgc3RyaW5nIGFuZCBzaG91bGQgbm90IG92ZXJ3cml0ZSB0aGUgcHJvZ3JhbWF0aWNhbGx5IHNldCB2YWx1ZS5cclxuICAgIGlmIChuYW1lKSB7XHJcbiAgICAgIHRoaXMuX25hbWUgPSBuYW1lO1xyXG4gICAgfVxyXG4gIH1cclxuICBfbmFtZTogc3RyaW5nO1xyXG5cclxuICBASW5wdXQoJ2lzU29ydGFibGUnKVxyXG4gIGdldCBpc1NvcnRhYmxlKCk6IGJvb2xlYW4geyByZXR1cm4gdGhpcy5faXNTb3J0YWJsZTsgfVxyXG4gIHNldCBpc1NvcnRhYmxlKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICBpZiAodmFsdWUpIHtcclxuICAgICAgdGhpcy5faXNTb3J0YWJsZSA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHRoaXMuX2lzU29ydGFibGUgPSBmYWxzZTtcclxuICB9XHJcbiAgX2lzU29ydGFibGU6IGJvb2xlYW47XHJcblxyXG4gIC8qKiBAZG9jcy1wcml2YXRlICovXHJcbiAgQENvbnRlbnRDaGlsZChEeGNDZWxsRGVmLCB7IHN0YXRpYzp0cnVlIH0pIGNlbGw6IER4Y0NlbGxEZWY7XHJcblxyXG4gIGNvbnN0cnVjdG9yKEBJbmplY3QoRFhDX1JFU1VMVFNFVF9UQUJMRSkgQE9wdGlvbmFsKCkgcHVibGljIF90YWJsZT86IGFueSkge1xyXG4gICAgc3VwZXIoKTtcclxuICB9XHJcbn1cclxuIl19