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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydGluZy5kaXJlY3RpdmUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXJlc3VsdGFibGUvZGlyZWN0aXZlcy9zb3J0aW5nLmRpcmVjdGl2ZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQUUsZ0JBQWdCLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3ZHLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSxVQUFVLENBQUM7Ozs7O0FBTzFDLE1BQU0sT0FBTyxRQUFROzs7Ozs7SUFrQ25CLFlBQW1CLFVBQXNCLEVBQVEsZ0JBQWtDLEVBQ3JFLE1BQTJCO1FBRHRCLGVBQVUsR0FBVixVQUFVLENBQVk7UUFBUSxxQkFBZ0IsR0FBaEIsZ0JBQWdCLENBQWtCO1FBRWpGLElBQUcsTUFBTSxFQUFDO1lBQ1IsSUFBSSxDQUFDLE1BQU0sR0FBRyxNQUFNLENBQUM7WUFDckIsa0NBQWtDO1lBQ2xDLE1BQU0sQ0FBQyxtQkFBbUIsQ0FBQyxJQUFJLENBQUMsQ0FBQztTQUNsQztJQUNILENBQUM7Ozs7O0lBOUJzQixLQUFLO1FBQzFCLElBQUcsSUFBSSxDQUFDLFFBQVEsS0FBSyxNQUFNLEVBQUM7O2dCQUN0QixRQUFRLEdBQUcsSUFBSSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsRUFBRTs7O2dCQUMzQyxVQUFVLEdBQUcsUUFBUSxDQUFDLEtBQUssQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUM7WUFDdkMsSUFBSSxDQUFDLEtBQUssR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLGtCQUFrQixFQUFFLENBQUMsR0FBRyxDQUFDLFVBQVUsQ0FBQyxDQUFDO1lBQzlELElBQUcsSUFBSSxDQUFDLEtBQUssS0FBSyxTQUFTLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxNQUFNLEVBQUM7Z0JBQ25ELElBQUksQ0FBQyxLQUFLLEdBQUcsSUFBSSxDQUFDO2dCQUNsQixJQUFJLENBQUMsTUFBTSxDQUFDLGtCQUFrQixFQUFFLENBQUMsR0FBRyxDQUFDLFVBQVUsRUFBQyxJQUFJLENBQUMsQ0FBQztnQkFDdEQsSUFBSSxDQUFDLE1BQU0sQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLENBQUM7YUFDakM7aUJBQ0ksSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLElBQUksRUFBQztnQkFDM0IsSUFBSSxDQUFDLEtBQUssR0FBRyxNQUFNLENBQUM7Z0JBQ3BCLElBQUksQ0FBQyxNQUFNLENBQUMsa0JBQWtCLEVBQUUsQ0FBQyxHQUFHLENBQUMsVUFBVSxFQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUN4RCxJQUFJLENBQUMsTUFBTSxDQUFDLGNBQWMsQ0FBQyxJQUFJLENBQUMsQ0FBQzthQUNsQzs7Z0JBQ0csU0FBUyxHQUFHLFFBQVEsQ0FBQyxjQUFjLENBQUMsUUFBUSxDQUFDO1lBQ2pELFNBQVMsQ0FBQyxZQUFZLENBQUMsT0FBTyxFQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztZQUMzQyxJQUFJLENBQUMsTUFBTSxDQUFDLGdCQUFnQixDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMseURBQXlEO1lBQ2pHLElBQUksQ0FBQyxNQUFNLENBQUMsU0FBUyxDQUFDLFVBQVUsRUFBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQyxlQUFlO1lBQzdELElBQUksQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUFDLENBQUMsRUFBQyxPQUFPLENBQUMsQ0FBQyxDQUFDLHVDQUF1QztTQUN6RTtJQUNILENBQUM7OztZQWpDRixTQUFTLFNBQUMsRUFBQyxRQUFRLEVBQUUsWUFBWSxFQUFDOzs7O1lBUE0sVUFBVTtZQUFFLGdCQUFnQjtZQUM1RCxjQUFjLHVCQTBDbEIsUUFBUTs7O3VCQTlCVixLQUFLLFNBQUMsVUFBVTtvQkFNaEIsWUFBWSxTQUFDLE9BQU87Ozs7SUFUckIseUJBQWE7O0lBR2IsNEJBQW9DOztJQUdwQywwQkFBNEI7O0lBMEJoQiw4QkFBNkI7O0lBQUMsb0NBQXlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgRGlyZWN0aXZlLCBJbnB1dCwgSG9zdExpc3RlbmVyLCBFbGVtZW50UmVmLCBWaWV3Q29udGFpbmVyUmVmLCBPcHRpb25hbCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBEeGNSZXN1bHRUYWJsZSB9IGZyb20gJy4uL3RhYmxlJztcclxuXHJcbi8qKlxyXG4gKiBQcm92aWRlcyBhIGhhbmRsZSBmb3Igc29ydGluZyByb3dzIHVzaW5nIHRhYmxlJ3MgaGVhZGVycy5cclxuICogQGRvY3MtcHJpdmF0ZVxyXG4gKi9cclxuQERpcmVjdGl2ZSh7c2VsZWN0b3I6ICdbb3JkZXJpbmddJ30pXHJcbmV4cG9ydCBjbGFzcyBPcmRlcmluZyB7XHJcbiAgLy9IZWFkZXIgc29ydGluZyBzdGF0ZSAgXHJcbiAgc3RhdGU6c3RyaW5nO1xyXG5cclxuICAvL0lmIGhlYWRlciBpcyBzb3J0YWJsZVxyXG4gIEBJbnB1dCgnb3JkZXJpbmcnKSBvcmRlcmluZzogc3RyaW5nO1xyXG5cclxuICAvL1BhcmVudCBSZXN1bHRzZXQgdGFibGVcclxuICBwYXJlbnQ6IER4Y1Jlc3VsdFRhYmxlPGFueT47XHJcblxyXG4gIC8vQ2xpY2sgZXZlbnQgdG8gY2hhbmdlIHN0YXRlcyBhbmQgaWNvbnNcclxuICBASG9zdExpc3RlbmVyKCdjbGljaycpIGNsaWNrKCkge1xyXG4gICAgaWYodGhpcy5vcmRlcmluZyA9PT0gXCJ0cnVlXCIpe1xyXG4gICAgICBsZXQgaWRIZWFkZXIgPSB0aGlzLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5pZDsgLy9FeGFtcGxlOiBoZWFkZXItdXNlclxyXG4gICAgICBsZXQgY29sdW1uTmFtZSA9IGlkSGVhZGVyLnNwbGl0KFwiLVwiKVsxXTsgXHJcbiAgICAgIHRoaXMuc3RhdGUgPSB0aGlzLnBhcmVudC5nZXRNYXBTdGF0ZUhlYWRlcnMoKS5nZXQoY29sdW1uTmFtZSk7XHJcbiAgICAgIGlmKHRoaXMuc3RhdGUgPT09IFwiZGVmYXVsdFwiIHx8IHRoaXMuc3RhdGUgPT09IFwiZG93blwiKXtcclxuICAgICAgICB0aGlzLnN0YXRlID0gXCJ1cFwiO1xyXG4gICAgICAgIHRoaXMucGFyZW50LmdldE1hcFN0YXRlSGVhZGVycygpLnNldChjb2x1bW5OYW1lLFwidXBcIik7XHJcbiAgICAgICAgdGhpcy5wYXJlbnQuY2hhbmdlQXNjSWNvbih0aGlzKTtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIGlmICh0aGlzLnN0YXRlID09PSBcInVwXCIpe1xyXG4gICAgICAgIHRoaXMuc3RhdGUgPSBcImRvd25cIjtcclxuICAgICAgICB0aGlzLnBhcmVudC5nZXRNYXBTdGF0ZUhlYWRlcnMoKS5zZXQoY29sdW1uTmFtZSxcImRvd25cIik7XHJcbiAgICAgICAgdGhpcy5wYXJlbnQuY2hhbmdlRGVzY0ljb24odGhpcyk7XHJcbiAgICAgIH1cclxuICAgICAgbGV0IGRpdkhlYWRlciA9IGRvY3VtZW50LmdldEVsZW1lbnRCeUlkKGlkSGVhZGVyKTtcclxuICAgICAgZGl2SGVhZGVyLnNldEF0dHJpYnV0ZShcInN0YXRlXCIsdGhpcy5zdGF0ZSk7XHJcbiAgICAgIHRoaXMucGFyZW50LnJlbW92ZU90aGVyU29ydHMoaWRIZWFkZXIpOyAvL1JlbW92ZSBhbGwgaGVhZGVyJ3Mgc3RhdGUgZGlmZmVyZW50IGZyb20gZGVmYXVsdCBzdGF0ZS5cclxuICAgICAgdGhpcy5wYXJlbnQuc29ydENlbGxzKGNvbHVtbk5hbWUsdGhpcy5zdGF0ZSk7IC8vU29ydCBhbGwgZGF0YVxyXG4gICAgICB0aGlzLnBhcmVudC5uYXZpZ2F0ZSgxLCdmaXJzdCcpOyAvL05hdmVnYXRlIHRvIGZpcnN0IHBhZ2UgZnJvbSBwYWdpbmF0b3JcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHB1YmxpYyBlbGVtZW50UmVmOiBFbGVtZW50UmVmLHB1YmxpYyB2aWV3Q29udGFpbmVyUmVmOiBWaWV3Q29udGFpbmVyUmVmLFxyXG4gICAgQE9wdGlvbmFsKCkgcGFyZW50OiBEeGNSZXN1bHRUYWJsZTxhbnk+KSB7XHJcbiAgICBpZihwYXJlbnQpe1xyXG4gICAgICB0aGlzLnBhcmVudCA9IHBhcmVudDtcclxuICAgICAgLy9SZWdpc3RlciBkaXJlY3RpdmUgaW4gdGhlIHBhcmVudFxyXG4gICAgICBwYXJlbnQucmVnaXN0ZXJPcmRlcmluZ1JlZih0aGlzKTtcclxuICAgIH1cclxuICB9XHJcbn0iXX0=