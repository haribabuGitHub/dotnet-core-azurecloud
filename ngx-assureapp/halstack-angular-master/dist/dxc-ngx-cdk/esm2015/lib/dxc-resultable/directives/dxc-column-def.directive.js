import { Directive, Input, ContentChild, Inject, Optional, } from "@angular/core";
import { DxcCellDef } from "./dxc-cell-def.directive";
import { DXC_RESULTSET_TABLE } from "./../tokens";
import { coerceNumberProperty } from '@angular/cdk/coercion';
/** Base interface for a cell definition. Captures a column's cell template definition. */
// Boilerplate for applying mixins to CdkColumnDef.
/** @docs-private */
class DxcColumnDefBase {
}
const _DxcColumnDefBase = DxcColumnDefBase;
/**
 * Column definition for the CDK table.
 * Defines a set of cells available for a table column.
 */
export class DxcColumnDef extends _DxcColumnDefBase {
    constructor(_table) {
        super();
        this._table = _table;
        this.sortable = { isSortable: false, propertyName: "" };
    }
    /** Unique name for this column. */
    get name() {
        return this._name;
    }
    set name(name) {
        // If the directive is set without a name (updated programatically), then this setter will
        // trigger with an empty string and should not overwrite the programatically set value.
        if (name) {
            this._name = name;
        }
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
}
DxcColumnDef.decorators = [
    { type: Directive, args: [{
                selector: "[dxcColumnDef]",
            },] }
];
DxcColumnDef.ctorParameters = () => [
    { type: undefined, decorators: [{ type: Inject, args: [DXC_RESULTSET_TABLE,] }, { type: Optional }] }
];
DxcColumnDef.propDecorators = {
    name: [{ type: Input, args: ["dxcColumnDef",] }],
    sortable: [{ type: Input, args: ["sortable",] }],
    tabIndexValue: [{ type: Input }],
    cell: [{ type: ContentChild, args: [DxcCellDef, { static: true },] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNvbHVtbi1kZWYuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtcmVzdWx0YWJsZS9kaXJlY3RpdmVzL2R4Yy1jb2x1bW4tZGVmLmRpcmVjdGl2ZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxZQUFZLEVBQ1osTUFBTSxFQUNOLFFBQVEsR0FDVCxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sMEJBQTBCLENBQUM7QUFDdEQsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sYUFBYSxDQUFDO0FBQ2xELE9BQU8sRUFBRSxvQkFBb0IsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBRTdELDBGQUEwRjtBQUUxRixtREFBbUQ7QUFDbkQsb0JBQW9CO0FBQ3BCLE1BQU0sZ0JBQWdCO0NBQUc7QUFDekIsTUFBTSxpQkFBaUIsR0FBNEIsZ0JBQWdCLENBQUM7QUFFcEU7OztHQUdHO0FBSUgsTUFBTSxPQUFPLFlBQWEsU0FBUSxpQkFBaUI7SUE2QmpELFlBQTRELE1BQVk7UUFDdEUsS0FBSyxFQUFFLENBQUM7UUFEa0QsV0FBTSxHQUFOLE1BQU0sQ0FBTTtRQWRyRCxhQUFRLEdBQUcsRUFBRSxVQUFVLEVBQUUsS0FBSyxFQUFFLFlBQVksRUFBRSxFQUFFLEVBQUUsQ0FBQztJQWdCdEUsQ0FBQztJQTlCRCxtQ0FBbUM7SUFDbkMsSUFDSSxJQUFJO1FBQ04sT0FBTyxJQUFJLENBQUMsS0FBSyxDQUFDO0lBQ3BCLENBQUM7SUFDRCxJQUFJLElBQUksQ0FBQyxJQUFZO1FBQ25CLDBGQUEwRjtRQUMxRix1RkFBdUY7UUFDdkYsSUFBSSxJQUFJLEVBQUU7WUFDUixJQUFJLENBQUMsS0FBSyxHQUFHLElBQUksQ0FBQztTQUNuQjtJQUNILENBQUM7SUFLRCxJQUNJLGFBQWE7UUFDZixPQUFPLElBQUksQ0FBQyxjQUFjLENBQUM7SUFDN0IsQ0FBQztJQUNELElBQUksYUFBYSxDQUFDLEtBQWE7UUFDN0IsSUFBSSxDQUFDLGNBQWMsR0FBRyxvQkFBb0IsQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNwRCxDQUFDOzs7WUExQkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxnQkFBZ0I7YUFDM0I7Ozs0Q0E4QmMsTUFBTSxTQUFDLG1CQUFtQixjQUFHLFFBQVE7OzttQkEzQmpELEtBQUssU0FBQyxjQUFjO3VCQWFwQixLQUFLLFNBQUMsVUFBVTs0QkFFaEIsS0FBSzttQkFVTCxZQUFZLFNBQUMsVUFBVSxFQUFFLEVBQUUsTUFBTSxFQUFFLElBQUksRUFBRSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgRGlyZWN0aXZlLFxyXG4gIElucHV0LFxyXG4gIENvbnRlbnRDaGlsZCxcclxuICBJbmplY3QsXHJcbiAgT3B0aW9uYWwsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRHhjQ2VsbERlZiB9IGZyb20gXCIuL2R4Yy1jZWxsLWRlZi5kaXJlY3RpdmVcIjtcclxuaW1wb3J0IHsgRFhDX1JFU1VMVFNFVF9UQUJMRSB9IGZyb20gXCIuLy4uL3Rva2Vuc1wiO1xyXG5pbXBvcnQgeyBjb2VyY2VOdW1iZXJQcm9wZXJ0eSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcblxyXG4vKiogQmFzZSBpbnRlcmZhY2UgZm9yIGEgY2VsbCBkZWZpbml0aW9uLiBDYXB0dXJlcyBhIGNvbHVtbidzIGNlbGwgdGVtcGxhdGUgZGVmaW5pdGlvbi4gKi9cclxuXHJcbi8vIEJvaWxlcnBsYXRlIGZvciBhcHBseWluZyBtaXhpbnMgdG8gQ2RrQ29sdW1uRGVmLlxyXG4vKiogQGRvY3MtcHJpdmF0ZSAqL1xyXG5jbGFzcyBEeGNDb2x1bW5EZWZCYXNlIHt9XHJcbmNvbnN0IF9EeGNDb2x1bW5EZWZCYXNlOiB0eXBlb2YgRHhjQ29sdW1uRGVmQmFzZSA9IER4Y0NvbHVtbkRlZkJhc2U7XHJcblxyXG4vKipcclxuICogQ29sdW1uIGRlZmluaXRpb24gZm9yIHRoZSBDREsgdGFibGUuXHJcbiAqIERlZmluZXMgYSBzZXQgb2YgY2VsbHMgYXZhaWxhYmxlIGZvciBhIHRhYmxlIGNvbHVtbi5cclxuICovXHJcbkBEaXJlY3RpdmUoe1xyXG4gIHNlbGVjdG9yOiBcIltkeGNDb2x1bW5EZWZdXCIsXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNDb2x1bW5EZWYgZXh0ZW5kcyBfRHhjQ29sdW1uRGVmQmFzZSB7XHJcbiAgLyoqIFVuaXF1ZSBuYW1lIGZvciB0aGlzIGNvbHVtbi4gKi9cclxuICBASW5wdXQoXCJkeGNDb2x1bW5EZWZcIilcclxuICBnZXQgbmFtZSgpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHRoaXMuX25hbWU7XHJcbiAgfVxyXG4gIHNldCBuYW1lKG5hbWU6IHN0cmluZykge1xyXG4gICAgLy8gSWYgdGhlIGRpcmVjdGl2ZSBpcyBzZXQgd2l0aG91dCBhIG5hbWUgKHVwZGF0ZWQgcHJvZ3JhbWF0aWNhbGx5KSwgdGhlbiB0aGlzIHNldHRlciB3aWxsXHJcbiAgICAvLyB0cmlnZ2VyIHdpdGggYW4gZW1wdHkgc3RyaW5nIGFuZCBzaG91bGQgbm90IG92ZXJ3cml0ZSB0aGUgcHJvZ3JhbWF0aWNhbGx5IHNldCB2YWx1ZS5cclxuICAgIGlmIChuYW1lKSB7XHJcbiAgICAgIHRoaXMuX25hbWUgPSBuYW1lO1xyXG4gICAgfVxyXG4gIH1cclxuICBfbmFtZTogc3RyaW5nO1xyXG5cclxuICBASW5wdXQoXCJzb3J0YWJsZVwiKSBzb3J0YWJsZSA9IHsgaXNTb3J0YWJsZTogZmFsc2UsIHByb3BlcnR5TmFtZTogXCJcIiB9O1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuXHJcbiAgLyoqIEBkb2NzLXByaXZhdGUgKi9cclxuICBAQ29udGVudENoaWxkKER4Y0NlbGxEZWYsIHsgc3RhdGljOiB0cnVlIH0pIGNlbGw6IER4Y0NlbGxEZWY7XHJcblxyXG4gIGNvbnN0cnVjdG9yKEBJbmplY3QoRFhDX1JFU1VMVFNFVF9UQUJMRSkgQE9wdGlvbmFsKCkgcHVibGljIF90YWJsZT86IGFueSkge1xyXG4gICAgc3VwZXIoKTtcclxuICB9XHJcbn1cclxuIl19