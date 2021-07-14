import { Directive, Input, HostListener, ElementRef, ViewContainerRef, Optional, } from "@angular/core";
import { DxcResultTable } from "../table";
/**
 * Provides a handle for sorting rows using table's headers.
 * @docs-private
 */
export class Ordering {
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
    click() {
        if (this.ordering === "true") {
            let idHeader = this.elementRef.nativeElement.id; //Example: header-user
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
            let divHeader = document.getElementById(idHeader);
            divHeader.setAttribute("state", this.state);
            this.parent.removeOtherSorts(idHeader); //Remove all header's state different from default state.
            this.parent.sortCells(this.propertyname, this.state); //Sort all data
            this.parent.navigate(1, "first"); //Navegate to first page from paginator
        }
    }
}
Ordering.decorators = [
    { type: Directive, args: [{ selector: "[ordering]" },] }
];
Ordering.ctorParameters = () => [
    { type: ElementRef },
    { type: ViewContainerRef },
    { type: DxcResultTable, decorators: [{ type: Optional }] }
];
Ordering.propDecorators = {
    ordering: [{ type: Input, args: ["ordering",] }],
    propertyname: [{ type: Input, args: ["propertyname",] }],
    click: [{ type: HostListener, args: ["click",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydGluZy5kaXJlY3RpdmUuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1yZXN1bHRhYmxlL2RpcmVjdGl2ZXMvc29ydGluZy5kaXJlY3RpdmUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsWUFBWSxFQUNaLFVBQVUsRUFDVixnQkFBZ0IsRUFDaEIsUUFBUSxHQUNULE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFFMUM7OztHQUdHO0FBRUgsTUFBTSxPQUFPLFFBQVE7SUFtQ25CLFlBQ1MsVUFBc0IsRUFDdEIsZ0JBQWtDLEVBQzdCLE1BQTJCO1FBRmhDLGVBQVUsR0FBVixVQUFVLENBQVk7UUFDdEIscUJBQWdCLEdBQWhCLGdCQUFnQixDQUFrQjtRQUd6QyxJQUFJLE1BQU0sRUFBRTtZQUNWLElBQUksQ0FBQyxNQUFNLEdBQUcsTUFBTSxDQUFDO1lBQ3JCLGtDQUFrQztZQUNsQyxNQUFNLENBQUMsbUJBQW1CLENBQUMsSUFBSSxDQUFDLENBQUM7U0FDbEM7SUFDSCxDQUFDO0lBakNELHdDQUF3QztJQUNqQixLQUFLO1FBQzFCLElBQUksSUFBSSxDQUFDLFFBQVEsS0FBSyxNQUFNLEVBQUU7WUFDNUIsSUFBSSxRQUFRLEdBQUcsSUFBSSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsRUFBRSxDQUFDLENBQUMsc0JBQXNCO1lBQ3ZFLElBQUksVUFBVSxHQUFHLFFBQVEsQ0FBQyxLQUFLLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUM7WUFDeEMsSUFBSSxDQUFDLEtBQUssR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLGtCQUFrQixFQUFFLENBQUMsR0FBRyxDQUFDLFVBQVUsQ0FBQyxDQUFDO1lBQzlELElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxTQUFTLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxNQUFNLEVBQUU7Z0JBQ3JELElBQUksQ0FBQyxLQUFLLEdBQUcsSUFBSSxDQUFDO2dCQUNsQixJQUFJLENBQUMsTUFBTSxDQUFDLGtCQUFrQixFQUFFLENBQUMsR0FBRyxDQUFDLFVBQVUsRUFBRSxJQUFJLENBQUMsQ0FBQztnQkFDdkQsSUFBSSxDQUFDLE1BQU0sQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLENBQUM7YUFDakM7aUJBQU0sSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLElBQUksRUFBRTtnQkFDOUIsSUFBSSxDQUFDLEtBQUssR0FBRyxNQUFNLENBQUM7Z0JBQ3BCLElBQUksQ0FBQyxNQUFNLENBQUMsa0JBQWtCLEVBQUUsQ0FBQyxHQUFHLENBQUMsVUFBVSxFQUFFLE1BQU0sQ0FBQyxDQUFDO2dCQUN6RCxJQUFJLENBQUMsTUFBTSxDQUFDLGNBQWMsQ0FBQyxJQUFJLENBQUMsQ0FBQzthQUNsQztZQUNELElBQUksU0FBUyxHQUFHLFFBQVEsQ0FBQyxjQUFjLENBQUMsUUFBUSxDQUFDLENBQUM7WUFDbEQsU0FBUyxDQUFDLFlBQVksQ0FBQyxPQUFPLEVBQUUsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1lBQzVDLElBQUksQ0FBQyxNQUFNLENBQUMsZ0JBQWdCLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyx5REFBeUQ7WUFDakcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLFlBQVksRUFBRSxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQyxlQUFlO1lBQ3JFLElBQUksQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUFDLENBQUMsRUFBRSxPQUFPLENBQUMsQ0FBQyxDQUFDLHVDQUF1QztTQUMxRTtJQUNILENBQUM7OztZQWxDRixTQUFTLFNBQUMsRUFBRSxRQUFRLEVBQUUsWUFBWSxFQUFFOzs7WUFWbkMsVUFBVTtZQUNWLGdCQUFnQjtZQUdULGNBQWMsdUJBNkNsQixRQUFROzs7dUJBakNWLEtBQUssU0FBQyxVQUFVOzJCQUVoQixLQUFLLFNBQUMsY0FBYztvQkFNcEIsWUFBWSxTQUFDLE9BQU8iLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIERpcmVjdGl2ZSxcclxuICBJbnB1dCxcclxuICBIb3N0TGlzdGVuZXIsXHJcbiAgRWxlbWVudFJlZixcclxuICBWaWV3Q29udGFpbmVyUmVmLFxyXG4gIE9wdGlvbmFsLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IER4Y1Jlc3VsdFRhYmxlIH0gZnJvbSBcIi4uL3RhYmxlXCI7XHJcblxyXG4vKipcclxuICogUHJvdmlkZXMgYSBoYW5kbGUgZm9yIHNvcnRpbmcgcm93cyB1c2luZyB0YWJsZSdzIGhlYWRlcnMuXHJcbiAqIEBkb2NzLXByaXZhdGVcclxuICovXHJcbkBEaXJlY3RpdmUoeyBzZWxlY3RvcjogXCJbb3JkZXJpbmddXCIgfSlcclxuZXhwb3J0IGNsYXNzIE9yZGVyaW5nIHtcclxuICAvL0hlYWRlciBzb3J0aW5nIHN0YXRlXHJcbiAgc3RhdGU6IHN0cmluZztcclxuXHJcbiAgLy9JZiBoZWFkZXIgaXMgc29ydGFibGVcclxuICBASW5wdXQoXCJvcmRlcmluZ1wiKSBvcmRlcmluZzogc3RyaW5nO1xyXG5cclxuICBASW5wdXQoXCJwcm9wZXJ0eW5hbWVcIikgcHJvcGVydHluYW1lOiBzdHJpbmc7XHJcblxyXG4gIC8vUGFyZW50IFJlc3VsdHNldCB0YWJsZVxyXG4gIHBhcmVudDogRHhjUmVzdWx0VGFibGU8YW55PjtcclxuXHJcbiAgLy9DbGljayBldmVudCB0byBjaGFuZ2Ugc3RhdGVzIGFuZCBpY29uc1xyXG4gIEBIb3N0TGlzdGVuZXIoXCJjbGlja1wiKSBjbGljaygpIHtcclxuICAgIGlmICh0aGlzLm9yZGVyaW5nID09PSBcInRydWVcIikge1xyXG4gICAgICBsZXQgaWRIZWFkZXIgPSB0aGlzLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5pZDsgLy9FeGFtcGxlOiBoZWFkZXItdXNlclxyXG4gICAgICBsZXQgY29sdW1uTmFtZSA9IGlkSGVhZGVyLnNwbGl0KFwiLVwiKVsxXTtcclxuICAgICAgdGhpcy5zdGF0ZSA9IHRoaXMucGFyZW50LmdldE1hcFN0YXRlSGVhZGVycygpLmdldChjb2x1bW5OYW1lKTtcclxuICAgICAgaWYgKHRoaXMuc3RhdGUgPT09IFwiZGVmYXVsdFwiIHx8IHRoaXMuc3RhdGUgPT09IFwiZG93blwiKSB7XHJcbiAgICAgICAgdGhpcy5zdGF0ZSA9IFwidXBcIjtcclxuICAgICAgICB0aGlzLnBhcmVudC5nZXRNYXBTdGF0ZUhlYWRlcnMoKS5zZXQoY29sdW1uTmFtZSwgXCJ1cFwiKTtcclxuICAgICAgICB0aGlzLnBhcmVudC5jaGFuZ2VBc2NJY29uKHRoaXMpO1xyXG4gICAgICB9IGVsc2UgaWYgKHRoaXMuc3RhdGUgPT09IFwidXBcIikge1xyXG4gICAgICAgIHRoaXMuc3RhdGUgPSBcImRvd25cIjtcclxuICAgICAgICB0aGlzLnBhcmVudC5nZXRNYXBTdGF0ZUhlYWRlcnMoKS5zZXQoY29sdW1uTmFtZSwgXCJkb3duXCIpO1xyXG4gICAgICAgIHRoaXMucGFyZW50LmNoYW5nZURlc2NJY29uKHRoaXMpO1xyXG4gICAgICB9XHJcbiAgICAgIGxldCBkaXZIZWFkZXIgPSBkb2N1bWVudC5nZXRFbGVtZW50QnlJZChpZEhlYWRlcik7XHJcbiAgICAgIGRpdkhlYWRlci5zZXRBdHRyaWJ1dGUoXCJzdGF0ZVwiLCB0aGlzLnN0YXRlKTtcclxuICAgICAgdGhpcy5wYXJlbnQucmVtb3ZlT3RoZXJTb3J0cyhpZEhlYWRlcik7IC8vUmVtb3ZlIGFsbCBoZWFkZXIncyBzdGF0ZSBkaWZmZXJlbnQgZnJvbSBkZWZhdWx0IHN0YXRlLlxyXG4gICAgICB0aGlzLnBhcmVudC5zb3J0Q2VsbHModGhpcy5wcm9wZXJ0eW5hbWUsIHRoaXMuc3RhdGUpOyAvL1NvcnQgYWxsIGRhdGFcclxuICAgICAgdGhpcy5wYXJlbnQubmF2aWdhdGUoMSwgXCJmaXJzdFwiKTsgLy9OYXZlZ2F0ZSB0byBmaXJzdCBwYWdlIGZyb20gcGFnaW5hdG9yXHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHB1YmxpYyBlbGVtZW50UmVmOiBFbGVtZW50UmVmLFxyXG4gICAgcHVibGljIHZpZXdDb250YWluZXJSZWY6IFZpZXdDb250YWluZXJSZWYsXHJcbiAgICBAT3B0aW9uYWwoKSBwYXJlbnQ6IER4Y1Jlc3VsdFRhYmxlPGFueT5cclxuICApIHtcclxuICAgIGlmIChwYXJlbnQpIHtcclxuICAgICAgdGhpcy5wYXJlbnQgPSBwYXJlbnQ7XHJcbiAgICAgIC8vUmVnaXN0ZXIgZGlyZWN0aXZlIGluIHRoZSBwYXJlbnRcclxuICAgICAgcGFyZW50LnJlZ2lzdGVyT3JkZXJpbmdSZWYodGhpcyk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==