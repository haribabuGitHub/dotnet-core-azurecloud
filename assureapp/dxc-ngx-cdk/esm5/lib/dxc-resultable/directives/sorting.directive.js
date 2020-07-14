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
var Ordering = /** @class */ (function () {
    function Ordering(elementRef, viewContainerRef, parent) {
        this.elementRef = elementRef;
        this.viewContainerRef = viewContainerRef;
        if (parent) {
            this.parent = parent;
            //Register directive in the parent
            parent.registerOrderingRef(this);
        }
    }
    //Click event to change states and icons
    //Click event to change states and icons
    /**
     * @return {?}
     */
    Ordering.prototype.click = 
    //Click event to change states and icons
    /**
     * @return {?}
     */
    function () {
        if (this.ordering === "true") {
            /** @type {?} */
            var idHeader = this.elementRef.nativeElement.id;
            //Example: header-user
            /** @type {?} */
            var columnName = idHeader.split("-")[1];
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
            var divHeader = document.getElementById(idHeader);
            divHeader.setAttribute("state", this.state);
            this.parent.removeOtherSorts(idHeader); //Remove all header's state different from default state.
            this.parent.sortCells(columnName, this.state); //Sort all data
            this.parent.navigate(1, 'first'); //Navegate to first page from paginator
        }
    };
    Ordering.decorators = [
        { type: Directive, args: [{ selector: '[ordering]' },] }
    ];
    /** @nocollapse */
    Ordering.ctorParameters = function () { return [
        { type: ElementRef },
        { type: ViewContainerRef },
        { type: DxcResultTable, decorators: [{ type: Optional }] }
    ]; };
    Ordering.propDecorators = {
        ordering: [{ type: Input, args: ['ordering',] }],
        click: [{ type: HostListener, args: ['click',] }]
    };
    return Ordering;
}());
export { Ordering };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydGluZy5kaXJlY3RpdmUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXJlc3VsdGFibGUvZGlyZWN0aXZlcy9zb3J0aW5nLmRpcmVjdGl2ZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQUUsZ0JBQWdCLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3ZHLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSxVQUFVLENBQUM7Ozs7O0FBTTFDO0lBbUNFLGtCQUFtQixVQUFzQixFQUFRLGdCQUFrQyxFQUNyRSxNQUEyQjtRQUR0QixlQUFVLEdBQVYsVUFBVSxDQUFZO1FBQVEscUJBQWdCLEdBQWhCLGdCQUFnQixDQUFrQjtRQUVqRixJQUFHLE1BQU0sRUFBQztZQUNSLElBQUksQ0FBQyxNQUFNLEdBQUcsTUFBTSxDQUFDO1lBQ3JCLGtDQUFrQztZQUNsQyxNQUFNLENBQUMsbUJBQW1CLENBQUMsSUFBSSxDQUFDLENBQUM7U0FDbEM7SUFDSCxDQUFDO0lBL0JELHdDQUF3Qzs7Ozs7SUFDakIsd0JBQUs7Ozs7O0lBQTVCO1FBQ0UsSUFBRyxJQUFJLENBQUMsUUFBUSxLQUFLLE1BQU0sRUFBQzs7Z0JBQ3RCLFFBQVEsR0FBRyxJQUFJLENBQUMsVUFBVSxDQUFDLGFBQWEsQ0FBQyxFQUFFOzs7Z0JBQzNDLFVBQVUsR0FBRyxRQUFRLENBQUMsS0FBSyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQztZQUN2QyxJQUFJLENBQUMsS0FBSyxHQUFHLElBQUksQ0FBQyxNQUFNLENBQUMsa0JBQWtCLEVBQUUsQ0FBQyxHQUFHLENBQUMsVUFBVSxDQUFDLENBQUM7WUFDOUQsSUFBRyxJQUFJLENBQUMsS0FBSyxLQUFLLFNBQVMsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLE1BQU0sRUFBQztnQkFDbkQsSUFBSSxDQUFDLEtBQUssR0FBRyxJQUFJLENBQUM7Z0JBQ2xCLElBQUksQ0FBQyxNQUFNLENBQUMsa0JBQWtCLEVBQUUsQ0FBQyxHQUFHLENBQUMsVUFBVSxFQUFDLElBQUksQ0FBQyxDQUFDO2dCQUN0RCxJQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsQ0FBQzthQUNqQztpQkFDSSxJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssSUFBSSxFQUFDO2dCQUMzQixJQUFJLENBQUMsS0FBSyxHQUFHLE1BQU0sQ0FBQztnQkFDcEIsSUFBSSxDQUFDLE1BQU0sQ0FBQyxrQkFBa0IsRUFBRSxDQUFDLEdBQUcsQ0FBQyxVQUFVLEVBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ3hELElBQUksQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLElBQUksQ0FBQyxDQUFDO2FBQ2xDOztnQkFDRyxTQUFTLEdBQUcsUUFBUSxDQUFDLGNBQWMsQ0FBQyxRQUFRLENBQUM7WUFDakQsU0FBUyxDQUFDLFlBQVksQ0FBQyxPQUFPLEVBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1lBQzNDLElBQUksQ0FBQyxNQUFNLENBQUMsZ0JBQWdCLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyx5REFBeUQ7WUFDakcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxTQUFTLENBQUMsVUFBVSxFQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDLGVBQWU7WUFDN0QsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLENBQUMsQ0FBQyxFQUFDLE9BQU8sQ0FBQyxDQUFDLENBQUMsdUNBQXVDO1NBQ3pFO0lBQ0gsQ0FBQzs7Z0JBakNGLFNBQVMsU0FBQyxFQUFDLFFBQVEsRUFBRSxZQUFZLEVBQUM7Ozs7Z0JBUE0sVUFBVTtnQkFBRSxnQkFBZ0I7Z0JBQzVELGNBQWMsdUJBMENsQixRQUFROzs7MkJBOUJWLEtBQUssU0FBQyxVQUFVO3dCQU1oQixZQUFZLFNBQUMsT0FBTzs7SUErQnZCLGVBQUM7Q0FBQSxBQTNDRCxJQTJDQztTQTFDWSxRQUFROzs7SUFFbkIseUJBQWE7O0lBR2IsNEJBQW9DOztJQUdwQywwQkFBNEI7O0lBMEJoQiw4QkFBNkI7O0lBQUMsb0NBQXlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgRGlyZWN0aXZlLCBJbnB1dCwgSG9zdExpc3RlbmVyLCBFbGVtZW50UmVmLCBWaWV3Q29udGFpbmVyUmVmLCBPcHRpb25hbCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBEeGNSZXN1bHRUYWJsZSB9IGZyb20gJy4uL3RhYmxlJztcclxuXHJcbi8qKlxyXG4gKiBQcm92aWRlcyBhIGhhbmRsZSBmb3Igc29ydGluZyByb3dzIHVzaW5nIHRhYmxlJ3MgaGVhZGVycy5cclxuICogQGRvY3MtcHJpdmF0ZVxyXG4gKi9cclxuQERpcmVjdGl2ZSh7c2VsZWN0b3I6ICdbb3JkZXJpbmddJ30pXHJcbmV4cG9ydCBjbGFzcyBPcmRlcmluZyB7XHJcbiAgLy9IZWFkZXIgc29ydGluZyBzdGF0ZSAgXHJcbiAgc3RhdGU6c3RyaW5nO1xyXG5cclxuICAvL0lmIGhlYWRlciBpcyBzb3J0YWJsZVxyXG4gIEBJbnB1dCgnb3JkZXJpbmcnKSBvcmRlcmluZzogc3RyaW5nO1xyXG5cclxuICAvL1BhcmVudCBSZXN1bHRzZXQgdGFibGVcclxuICBwYXJlbnQ6IER4Y1Jlc3VsdFRhYmxlPGFueT47XHJcblxyXG4gIC8vQ2xpY2sgZXZlbnQgdG8gY2hhbmdlIHN0YXRlcyBhbmQgaWNvbnNcclxuICBASG9zdExpc3RlbmVyKCdjbGljaycpIGNsaWNrKCkge1xyXG4gICAgaWYodGhpcy5vcmRlcmluZyA9PT0gXCJ0cnVlXCIpe1xyXG4gICAgICBsZXQgaWRIZWFkZXIgPSB0aGlzLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5pZDsgLy9FeGFtcGxlOiBoZWFkZXItdXNlclxyXG4gICAgICBsZXQgY29sdW1uTmFtZSA9IGlkSGVhZGVyLnNwbGl0KFwiLVwiKVsxXTsgXHJcbiAgICAgIHRoaXMuc3RhdGUgPSB0aGlzLnBhcmVudC5nZXRNYXBTdGF0ZUhlYWRlcnMoKS5nZXQoY29sdW1uTmFtZSk7XHJcbiAgICAgIGlmKHRoaXMuc3RhdGUgPT09IFwiZGVmYXVsdFwiIHx8IHRoaXMuc3RhdGUgPT09IFwiZG93blwiKXtcclxuICAgICAgICB0aGlzLnN0YXRlID0gXCJ1cFwiO1xyXG4gICAgICAgIHRoaXMucGFyZW50LmdldE1hcFN0YXRlSGVhZGVycygpLnNldChjb2x1bW5OYW1lLFwidXBcIik7XHJcbiAgICAgICAgdGhpcy5wYXJlbnQuY2hhbmdlQXNjSWNvbih0aGlzKTtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIGlmICh0aGlzLnN0YXRlID09PSBcInVwXCIpe1xyXG4gICAgICAgIHRoaXMuc3RhdGUgPSBcImRvd25cIjtcclxuICAgICAgICB0aGlzLnBhcmVudC5nZXRNYXBTdGF0ZUhlYWRlcnMoKS5zZXQoY29sdW1uTmFtZSxcImRvd25cIik7XHJcbiAgICAgICAgdGhpcy5wYXJlbnQuY2hhbmdlRGVzY0ljb24odGhpcyk7XHJcbiAgICAgIH1cclxuICAgICAgbGV0IGRpdkhlYWRlciA9IGRvY3VtZW50LmdldEVsZW1lbnRCeUlkKGlkSGVhZGVyKTtcclxuICAgICAgZGl2SGVhZGVyLnNldEF0dHJpYnV0ZShcInN0YXRlXCIsdGhpcy5zdGF0ZSk7XHJcbiAgICAgIHRoaXMucGFyZW50LnJlbW92ZU90aGVyU29ydHMoaWRIZWFkZXIpOyAvL1JlbW92ZSBhbGwgaGVhZGVyJ3Mgc3RhdGUgZGlmZmVyZW50IGZyb20gZGVmYXVsdCBzdGF0ZS5cclxuICAgICAgdGhpcy5wYXJlbnQuc29ydENlbGxzKGNvbHVtbk5hbWUsdGhpcy5zdGF0ZSk7IC8vU29ydCBhbGwgZGF0YVxyXG4gICAgICB0aGlzLnBhcmVudC5uYXZpZ2F0ZSgxLCdmaXJzdCcpOyAvL05hdmVnYXRlIHRvIGZpcnN0IHBhZ2UgZnJvbSBwYWdpbmF0b3JcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHB1YmxpYyBlbGVtZW50UmVmOiBFbGVtZW50UmVmLHB1YmxpYyB2aWV3Q29udGFpbmVyUmVmOiBWaWV3Q29udGFpbmVyUmVmLFxyXG4gICAgQE9wdGlvbmFsKCkgcGFyZW50OiBEeGNSZXN1bHRUYWJsZTxhbnk+KSB7XHJcbiAgICBpZihwYXJlbnQpe1xyXG4gICAgICB0aGlzLnBhcmVudCA9IHBhcmVudDtcclxuICAgICAgLy9SZWdpc3RlciBkaXJlY3RpdmUgaW4gdGhlIHBhcmVudFxyXG4gICAgICBwYXJlbnQucmVnaXN0ZXJPcmRlcmluZ1JlZih0aGlzKTtcclxuICAgIH1cclxuICB9XHJcbn0iXX0=