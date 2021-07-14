/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/directives/sorting.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Directive, Input, HostListener, ElementRef, ViewContainerRef, Optional } from '@angular/core';
import { DxcResultTable } from '../table';
/**
 * Provides a handle for sorting rows using table's headers.
 * \@docs-private
 */
export class Ordering {
    /**
     * @param {?} elementRef
     * @param {?} viewContainerRef
     * @param {?} parent
     */
    constructor(elementRef, viewContainerRef, parent) {
        this.elementRef = elementRef;
        this.viewContainerRef = viewContainerRef;
        if (parent) {
            this.parent = parent;
            //Register directive in the parent
            parent.registerOrderingRef(this);
        }
    }
    //Click event to change states and icons
    /**
     * @return {?}
     */
    click() {
        if (this.ordering === "true") {
            /** @type {?} */
            let idHeader = this.elementRef.nativeElement.id;
            //Example: header-user
            /** @type {?} */
            let columnName = idHeader.split("-")[1];
            this.state = this.parent.getMapStateHeaders().get(columnName);
            if (this.state === "default" || this.state === "down") {
                this.state = "up";
                this.parent.getMapStateHeaders().set(columnName, "up");
                this.parent.changeAscIcon(this);
            }
            else if (this.state === "up") {
                this.state = "down";
                this.parent.getMapStateHeaders().set(columnName, "down");
                this.parent.changeDescIcon(this);
            }
            /** @type {?} */
            let divHeader = document.getElementById(idHeader);
            divHeader.setAttribute("state", this.state);
            this.parent.removeOtherSorts(idHeader); //Remove all header's state different from default state.
            this.parent.sortCells(columnName, this.state); //Sort all data
            this.parent.navigate(1, 'first'); //Navegate to first page from paginator
        }
    }
}
Ordering.decorators = [
    { type: Directive, args: [{ selector: '[ordering]' },] }
];
/** @nocollapse */
Ordering.ctorParameters = () => [
    { type: ElementRef },
    { type: ViewContainerRef },
    { type: DxcResultTable, decorators: [{ type: Optional }] }
];
Ordering.propDecorators = {
    ordering: [{ type: Input, args: ['ordering',] }],
    click: [{ type: HostListener, args: ['click',] }]
};
if (false) {
    /** @type {?} */
    Ordering.prototype.state;
    /** @type {?} */
    Ordering.prototype.ordering;
    /** @type {?} */
    Ordering.prototype.parent;
    /** @type {?} */
    Ordering.prototype.elementRef;
    /** @type {?} */
    Ordering.prototype.viewContainerRef;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydGluZy5kaXJlY3RpdmUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtcmVzdWx0YWJsZS9kaXJlY3RpdmVzL3NvcnRpbmcuZGlyZWN0aXZlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQUUsWUFBWSxFQUFFLFVBQVUsRUFBRSxnQkFBZ0IsRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDdkcsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLFVBQVUsQ0FBQzs7Ozs7QUFPMUMsTUFBTSxPQUFPLFFBQVE7Ozs7OztJQWtDbkIsWUFBbUIsVUFBc0IsRUFBUSxnQkFBa0MsRUFDckUsTUFBMkI7UUFEdEIsZUFBVSxHQUFWLFVBQVUsQ0FBWTtRQUFRLHFCQUFnQixHQUFoQixnQkFBZ0IsQ0FBa0I7UUFFakYsSUFBRyxNQUFNLEVBQUM7WUFDUixJQUFJLENBQUMsTUFBTSxHQUFHLE1BQU0sQ0FBQztZQUNyQixrQ0FBa0M7WUFDbEMsTUFBTSxDQUFDLG1CQUFtQixDQUFDLElBQUksQ0FBQyxDQUFDO1NBQ2xDO0lBQ0gsQ0FBQzs7Ozs7SUE5QnNCLEtBQUs7UUFDMUIsSUFBRyxJQUFJLENBQUMsUUFBUSxLQUFLLE1BQU0sRUFBQzs7Z0JBQ3RCLFFBQVEsR0FBRyxJQUFJLENBQUMsVUFBVSxDQUFDLGFBQWEsQ0FBQyxFQUFFOzs7Z0JBQzNDLFVBQVUsR0FBRyxRQUFRLENBQUMsS0FBSyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQztZQUN2QyxJQUFJLENBQUMsS0FBSyxHQUFHLElBQUksQ0FBQyxNQUFNLENBQUMsa0JBQWtCLEVBQUUsQ0FBQyxHQUFHLENBQUMsVUFBVSxDQUFDLENBQUM7WUFDOUQsSUFBRyxJQUFJLENBQUMsS0FBSyxLQUFLLFNBQVMsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLE1BQU0sRUFBQztnQkFDbkQsSUFBSSxDQUFDLEtBQUssR0FBRyxJQUFJLENBQUM7Z0JBQ2xCLElBQUksQ0FBQyxNQUFNLENBQUMsa0JBQWtCLEVBQUUsQ0FBQyxHQUFHLENBQUMsVUFBVSxFQUFDLElBQUksQ0FBQyxDQUFDO2dCQUN0RCxJQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsQ0FBQzthQUNqQztpQkFDSSxJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssSUFBSSxFQUFDO2dCQUMzQixJQUFJLENBQUMsS0FBSyxHQUFHLE1BQU0sQ0FBQztnQkFDcEIsSUFBSSxDQUFDLE1BQU0sQ0FBQyxrQkFBa0IsRUFBRSxDQUFDLEdBQUcsQ0FBQyxVQUFVLEVBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ3hELElBQUksQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLElBQUksQ0FBQyxDQUFDO2FBQ2xDOztnQkFDRyxTQUFTLEdBQUcsUUFBUSxDQUFDLGNBQWMsQ0FBQyxRQUFRLENBQUM7WUFDakQsU0FBUyxDQUFDLFlBQVksQ0FBQyxPQUFPLEVBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1lBQzNDLElBQUksQ0FBQyxNQUFNLENBQUMsZ0JBQWdCLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyx5REFBeUQ7WUFDakcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxTQUFTLENBQUMsVUFBVSxFQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDLGVBQWU7WUFDN0QsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLENBQUMsQ0FBQyxFQUFDLE9BQU8sQ0FBQyxDQUFDLENBQUMsdUNBQXVDO1NBQ3pFO0lBQ0gsQ0FBQzs7O1lBakNGLFNBQVMsU0FBQyxFQUFDLFFBQVEsRUFBRSxZQUFZLEVBQUM7Ozs7WUFQTSxVQUFVO1lBQUUsZ0JBQWdCO1lBQzVELGNBQWMsdUJBMENsQixRQUFROzs7dUJBOUJWLEtBQUssU0FBQyxVQUFVO29CQU1oQixZQUFZLFNBQUMsT0FBTzs7OztJQVRyQix5QkFBYTs7SUFHYiw0QkFBb0M7O0lBR3BDLDBCQUE0Qjs7SUEwQmhCLDhCQUE2Qjs7SUFBQyxvQ0FBeUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBEaXJlY3RpdmUsIElucHV0LCBIb3N0TGlzdGVuZXIsIEVsZW1lbnRSZWYsIFZpZXdDb250YWluZXJSZWYsIE9wdGlvbmFsIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IER4Y1Jlc3VsdFRhYmxlIH0gZnJvbSAnLi4vdGFibGUnO1xyXG5cclxuLyoqXHJcbiAqIFByb3ZpZGVzIGEgaGFuZGxlIGZvciBzb3J0aW5nIHJvd3MgdXNpbmcgdGFibGUncyBoZWFkZXJzLlxyXG4gKiBAZG9jcy1wcml2YXRlXHJcbiAqL1xyXG5ARGlyZWN0aXZlKHtzZWxlY3RvcjogJ1tvcmRlcmluZ10nfSlcclxuZXhwb3J0IGNsYXNzIE9yZGVyaW5nIHtcclxuICAvL0hlYWRlciBzb3J0aW5nIHN0YXRlICBcclxuICBzdGF0ZTpzdHJpbmc7XHJcblxyXG4gIC8vSWYgaGVhZGVyIGlzIHNvcnRhYmxlXHJcbiAgQElucHV0KCdvcmRlcmluZycpIG9yZGVyaW5nOiBzdHJpbmc7XHJcblxyXG4gIC8vUGFyZW50IFJlc3VsdHNldCB0YWJsZVxyXG4gIHBhcmVudDogRHhjUmVzdWx0VGFibGU8YW55PjtcclxuXHJcbiAgLy9DbGljayBldmVudCB0byBjaGFuZ2Ugc3RhdGVzIGFuZCBpY29uc1xyXG4gIEBIb3N0TGlzdGVuZXIoJ2NsaWNrJykgY2xpY2soKSB7XHJcbiAgICBpZih0aGlzLm9yZGVyaW5nID09PSBcInRydWVcIil7XHJcbiAgICAgIGxldCBpZEhlYWRlciA9IHRoaXMuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LmlkOyAvL0V4YW1wbGU6IGhlYWRlci11c2VyXHJcbiAgICAgIGxldCBjb2x1bW5OYW1lID0gaWRIZWFkZXIuc3BsaXQoXCItXCIpWzFdOyBcclxuICAgICAgdGhpcy5zdGF0ZSA9IHRoaXMucGFyZW50LmdldE1hcFN0YXRlSGVhZGVycygpLmdldChjb2x1bW5OYW1lKTtcclxuICAgICAgaWYodGhpcy5zdGF0ZSA9PT0gXCJkZWZhdWx0XCIgfHwgdGhpcy5zdGF0ZSA9PT0gXCJkb3duXCIpe1xyXG4gICAgICAgIHRoaXMuc3RhdGUgPSBcInVwXCI7XHJcbiAgICAgICAgdGhpcy5wYXJlbnQuZ2V0TWFwU3RhdGVIZWFkZXJzKCkuc2V0KGNvbHVtbk5hbWUsXCJ1cFwiKTtcclxuICAgICAgICB0aGlzLnBhcmVudC5jaGFuZ2VBc2NJY29uKHRoaXMpO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2UgaWYgKHRoaXMuc3RhdGUgPT09IFwidXBcIil7XHJcbiAgICAgICAgdGhpcy5zdGF0ZSA9IFwiZG93blwiO1xyXG4gICAgICAgIHRoaXMucGFyZW50LmdldE1hcFN0YXRlSGVhZGVycygpLnNldChjb2x1bW5OYW1lLFwiZG93blwiKTtcclxuICAgICAgICB0aGlzLnBhcmVudC5jaGFuZ2VEZXNjSWNvbih0aGlzKTtcclxuICAgICAgfVxyXG4gICAgICBsZXQgZGl2SGVhZGVyID0gZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoaWRIZWFkZXIpO1xyXG4gICAgICBkaXZIZWFkZXIuc2V0QXR0cmlidXRlKFwic3RhdGVcIix0aGlzLnN0YXRlKTtcclxuICAgICAgdGhpcy5wYXJlbnQucmVtb3ZlT3RoZXJTb3J0cyhpZEhlYWRlcik7IC8vUmVtb3ZlIGFsbCBoZWFkZXIncyBzdGF0ZSBkaWZmZXJlbnQgZnJvbSBkZWZhdWx0IHN0YXRlLlxyXG4gICAgICB0aGlzLnBhcmVudC5zb3J0Q2VsbHMoY29sdW1uTmFtZSx0aGlzLnN0YXRlKTsgLy9Tb3J0IGFsbCBkYXRhXHJcbiAgICAgIHRoaXMucGFyZW50Lm5hdmlnYXRlKDEsJ2ZpcnN0Jyk7IC8vTmF2ZWdhdGUgdG8gZmlyc3QgcGFnZSBmcm9tIHBhZ2luYXRvclxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgY29uc3RydWN0b3IocHVibGljIGVsZW1lbnRSZWY6IEVsZW1lbnRSZWYscHVibGljIHZpZXdDb250YWluZXJSZWY6IFZpZXdDb250YWluZXJSZWYsXHJcbiAgICBAT3B0aW9uYWwoKSBwYXJlbnQ6IER4Y1Jlc3VsdFRhYmxlPGFueT4pIHtcclxuICAgIGlmKHBhcmVudCl7XHJcbiAgICAgIHRoaXMucGFyZW50ID0gcGFyZW50O1xyXG4gICAgICAvL1JlZ2lzdGVyIGRpcmVjdGl2ZSBpbiB0aGUgcGFyZW50XHJcbiAgICAgIHBhcmVudC5yZWdpc3Rlck9yZGVyaW5nUmVmKHRoaXMpO1xyXG4gICAgfVxyXG4gIH1cclxufSJdfQ==