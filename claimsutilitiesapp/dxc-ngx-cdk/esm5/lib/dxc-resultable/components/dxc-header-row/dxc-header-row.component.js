/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/components/dxc-header-row/dxc-header-row.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, ChangeDetectionStrategy, ViewEncapsulation } from '@angular/core';
import { SortService } from '../../services/sort.service';
var DxcHeaderRowComponent = /** @class */ (function () {
    function DxcHeaderRowComponent(sortService) {
        this.sortService = sortService;
    }
    /**
     * @return {?}
     */
    DxcHeaderRowComponent.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        this.setSortIcon();
        this.setStyle();
    };
    /** Set style for sort header */
    /**
     * Set style for sort header
     * @private
     * @return {?}
     */
    DxcHeaderRowComponent.prototype.setStyle = /**
     * Set style for sort header
     * @private
     * @return {?}
     */
    function () {
        if (this.isSortable) {
            /** @type {?} */
            var divHeader = document.getElementById("header-" + this.columnName + "-" + this.parentClassName);
            divHeader.style.cursor = "pointer";
            divHeader.style.width = "fit-content";
        }
    };
    /** Paint icon for sorting depending on header state (up for asc, down for desc and default) */
    /**
     * Paint icon for sorting depending on header state (up for asc, down for desc and default)
     * @return {?}
     */
    DxcHeaderRowComponent.prototype.setSortIcon = /**
     * Paint icon for sorting depending on header state (up for asc, down for desc and default)
     * @return {?}
     */
    function () {
        if (this.isSortable) {
            /** @type {?} */
            var divHeader = document.getElementById("header-" + this.columnName + "-" + this.parentClassName);
            /** @type {?} */
            var spanIcon = document.getElementById("iconSort-" + this.columnName + "-" + this.parentClassName);
            switch (this.state) {
                case "up":
                    /** @type {?} */
                    var up = this.sortService.getAscIcon(this.columnName);
                    spanIcon.insertAdjacentHTML('beforeend', up);
                    divHeader.setAttribute("state", this.state);
                    break;
                case "down":
                    /** @type {?} */
                    var down = this.sortService.getDescIcon(this.columnName);
                    spanIcon.insertAdjacentHTML('beforeend', down);
                    divHeader.setAttribute("state", this.state);
                    break;
                default:
                    /** @type {?} */
                    var defaultIcon = this.sortService.getDefaultIcon(this.columnName);
                    spanIcon.insertAdjacentHTML('beforeend', defaultIcon);
                    divHeader.setAttribute("state", this.state);
                    break;
            }
        }
    };
    DxcHeaderRowComponent.decorators = [
        { type: Component, args: [{
                    selector: 'th',
                    template: "<div ordering=\"{{isSortable}}\" id=\"header-{{columnName}}-{{parentClassName}}\">{{columnName}} <span id=\"iconSort-{{columnName}}-{{parentClassName}}\" *ngIf=\"isSortable\"></span></div>",
                    changeDetection: ChangeDetectionStrategy.Default,
                    encapsulation: ViewEncapsulation.None,
                    providers: [SortService]
                }] }
    ];
    /** @nocollapse */
    DxcHeaderRowComponent.ctorParameters = function () { return [
        { type: SortService }
    ]; };
    return DxcHeaderRowComponent;
}());
export { DxcHeaderRowComponent };
if (false) {
    /** @type {?} */
    DxcHeaderRowComponent.prototype.columnName;
    /** @type {?} */
    DxcHeaderRowComponent.prototype.isSortable;
    /** @type {?} */
    DxcHeaderRowComponent.prototype.defaultSort;
    /** @type {?} */
    DxcHeaderRowComponent.prototype.ascSort;
    /** @type {?} */
    DxcHeaderRowComponent.prototype.descSort;
    /** @type {?} */
    DxcHeaderRowComponent.prototype.state;
    /** @type {?} */
    DxcHeaderRowComponent.prototype.parentClassName;
    /**
     * @type {?}
     * @private
     */
    DxcHeaderRowComponent.prototype.sortService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRlci1yb3cuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXJlc3VsdGFibGUvY29tcG9uZW50cy9keGMtaGVhZGVyLXJvdy9keGMtaGVhZGVyLXJvdy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLHVCQUF1QixFQUFFLGlCQUFpQixFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3RGLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSw2QkFBNkIsQ0FBQztBQUUxRDtJQW1CRSwrQkFBb0IsV0FBd0I7UUFBeEIsZ0JBQVcsR0FBWCxXQUFXLENBQWE7SUFBRSxDQUFDOzs7O0lBRS9DLCtDQUFlOzs7SUFBZjtRQUNFLElBQUksQ0FBQyxXQUFXLEVBQUUsQ0FBQztRQUNuQixJQUFJLENBQUMsUUFBUSxFQUFFLENBQUM7SUFDbEIsQ0FBQztJQUVELGdDQUFnQzs7Ozs7O0lBQ3hCLHdDQUFROzs7OztJQUFoQjtRQUNFLElBQUcsSUFBSSxDQUFDLFVBQVUsRUFBQzs7Z0JBQ2IsU0FBUyxHQUFHLFFBQVEsQ0FBQyxjQUFjLENBQUMsWUFBVSxJQUFJLENBQUMsVUFBVSxTQUFJLElBQUksQ0FBQyxlQUFpQixDQUFDO1lBQzVGLFNBQVMsQ0FBQyxLQUFLLENBQUMsTUFBTSxHQUFHLFNBQVMsQ0FBQztZQUNuQyxTQUFTLENBQUMsS0FBSyxDQUFDLEtBQUssR0FBRyxhQUFhLENBQUM7U0FDdkM7SUFDSCxDQUFDO0lBRUQsK0ZBQStGOzs7OztJQUMvRiwyQ0FBVzs7OztJQUFYO1FBQ0UsSUFBRyxJQUFJLENBQUMsVUFBVSxFQUFDOztnQkFDYixTQUFTLEdBQUcsUUFBUSxDQUFDLGNBQWMsQ0FBQyxZQUFVLElBQUksQ0FBQyxVQUFVLFNBQUksSUFBSSxDQUFDLGVBQWlCLENBQUM7O2dCQUN4RixRQUFRLEdBQUcsUUFBUSxDQUFDLGNBQWMsQ0FBQyxjQUFZLElBQUksQ0FBQyxVQUFVLFNBQUksSUFBSSxDQUFDLGVBQWlCLENBQUM7WUFDN0YsUUFBTyxJQUFJLENBQUMsS0FBSyxFQUFDO2dCQUNoQixLQUFLLElBQUk7O3dCQUNILEVBQUUsR0FBRyxJQUFJLENBQUMsV0FBVyxDQUFDLFVBQVUsQ0FBQyxJQUFJLENBQUMsVUFBVSxDQUFDO29CQUNyRCxRQUFRLENBQUMsa0JBQWtCLENBQUMsV0FBVyxFQUFFLEVBQUUsQ0FBQyxDQUFDO29CQUM3QyxTQUFTLENBQUMsWUFBWSxDQUFDLE9BQU8sRUFBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7b0JBQzNDLE1BQU07Z0JBQ1IsS0FBSyxNQUFNOzt3QkFDTCxJQUFJLEdBQUcsSUFBSSxDQUFDLFdBQVcsQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLFVBQVUsQ0FBQztvQkFDeEQsUUFBUSxDQUFDLGtCQUFrQixDQUFDLFdBQVcsRUFBRSxJQUFJLENBQUMsQ0FBQztvQkFDL0MsU0FBUyxDQUFDLFlBQVksQ0FBQyxPQUFPLEVBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO29CQUMzQyxNQUFNO2dCQUNSOzt3QkFDTSxXQUFXLEdBQUcsSUFBSSxDQUFDLFdBQVcsQ0FBQyxjQUFjLENBQUMsSUFBSSxDQUFDLFVBQVUsQ0FBQztvQkFDbEUsUUFBUSxDQUFDLGtCQUFrQixDQUFDLFdBQVcsRUFBRSxXQUFXLENBQUMsQ0FBQztvQkFDdEQsU0FBUyxDQUFDLFlBQVksQ0FBQyxPQUFPLEVBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO29CQUMzQyxNQUFNO2FBQ1Q7U0FDRjtJQUNILENBQUM7O2dCQTFERixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLElBQUk7b0JBQ2QsUUFBUSxFQUFFLDhMQUFzTDtvQkFDaE0sZUFBZSxFQUFFLHVCQUF1QixDQUFDLE9BQU87b0JBQ2hELGFBQWEsRUFBRSxpQkFBaUIsQ0FBQyxJQUFJO29CQUNyQyxTQUFTLEVBQUMsQ0FBQyxXQUFXLENBQUM7aUJBQ3hCOzs7O2dCQVJRLFdBQVc7O0lBOERwQiw0QkFBQztDQUFBLEFBNURELElBNERDO1NBckRZLHFCQUFxQjs7O0lBRWhDLDJDQUFrQjs7SUFDbEIsMkNBQW1COztJQUVuQiw0Q0FBb0I7O0lBQ3BCLHdDQUFnQjs7SUFDaEIseUNBQWlCOztJQUVqQixzQ0FBYzs7SUFDZCxnREFBcUI7Ozs7O0lBRVQsNENBQWdDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSwgVmlld0VuY2Fwc3VsYXRpb24gfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgU29ydFNlcnZpY2UgfSBmcm9tICcuLi8uLi9zZXJ2aWNlcy9zb3J0LnNlcnZpY2UnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICd0aCcsXHJcbiAgdGVtcGxhdGU6IGA8ZGl2IG9yZGVyaW5nPVwie3tpc1NvcnRhYmxlfX1cIiBpZD1cImhlYWRlci17e2NvbHVtbk5hbWV9fS17e3BhcmVudENsYXNzTmFtZX19XCI+e3tjb2x1bW5OYW1lfX0gPHNwYW4gaWQ9XCJpY29uU29ydC17e2NvbHVtbk5hbWV9fS17e3BhcmVudENsYXNzTmFtZX19XCIgKm5nSWY9XCJpc1NvcnRhYmxlXCI+PC9zcGFuPjwvZGl2PmAsXHJcbiAgY2hhbmdlRGV0ZWN0aW9uOiBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneS5EZWZhdWx0LFxyXG4gIGVuY2Fwc3VsYXRpb246IFZpZXdFbmNhcHN1bGF0aW9uLk5vbmUsXHJcbiAgcHJvdmlkZXJzOltTb3J0U2VydmljZV1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0hlYWRlclJvd0NvbXBvbmVudCB7XHJcblxyXG4gIGNvbHVtbk5hbWU6c3RyaW5nO1xyXG4gIGlzU29ydGFibGU6Ym9vbGVhbjtcclxuXHJcbiAgZGVmYXVsdFNvcnQ6IHN0cmluZztcclxuICBhc2NTb3J0OiBzdHJpbmc7XHJcbiAgZGVzY1NvcnQ6IHN0cmluZztcclxuXHJcbiAgc3RhdGU6IHN0cmluZztcclxuICBwYXJlbnRDbGFzc05hbWU6IGFueTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBzb3J0U2VydmljZTogU29ydFNlcnZpY2Upe31cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCl7XHJcbiAgICB0aGlzLnNldFNvcnRJY29uKCk7XHJcbiAgICB0aGlzLnNldFN0eWxlKCk7XHJcbiAgfVxyXG5cclxuICAvKiogU2V0IHN0eWxlIGZvciBzb3J0IGhlYWRlciAqL1xyXG4gIHByaXZhdGUgc2V0U3R5bGUoKXtcclxuICAgIGlmKHRoaXMuaXNTb3J0YWJsZSl7XHJcbiAgICAgIGxldCBkaXZIZWFkZXIgPSBkb2N1bWVudC5nZXRFbGVtZW50QnlJZChgaGVhZGVyLSR7dGhpcy5jb2x1bW5OYW1lfS0ke3RoaXMucGFyZW50Q2xhc3NOYW1lfWApO1xyXG4gICAgICBkaXZIZWFkZXIuc3R5bGUuY3Vyc29yID0gXCJwb2ludGVyXCI7XHJcbiAgICAgIGRpdkhlYWRlci5zdHlsZS53aWR0aCA9IFwiZml0LWNvbnRlbnRcIjtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8qKiBQYWludCBpY29uIGZvciBzb3J0aW5nIGRlcGVuZGluZyBvbiBoZWFkZXIgc3RhdGUgKHVwIGZvciBhc2MsIGRvd24gZm9yIGRlc2MgYW5kIGRlZmF1bHQpICovXHJcbiAgc2V0U29ydEljb24oKXtcclxuICAgIGlmKHRoaXMuaXNTb3J0YWJsZSl7XHJcbiAgICAgIGxldCBkaXZIZWFkZXIgPSBkb2N1bWVudC5nZXRFbGVtZW50QnlJZChgaGVhZGVyLSR7dGhpcy5jb2x1bW5OYW1lfS0ke3RoaXMucGFyZW50Q2xhc3NOYW1lfWApO1xyXG4gICAgICBsZXQgc3Bhbkljb24gPSBkb2N1bWVudC5nZXRFbGVtZW50QnlJZChgaWNvblNvcnQtJHt0aGlzLmNvbHVtbk5hbWV9LSR7dGhpcy5wYXJlbnRDbGFzc05hbWV9YCk7XHJcbiAgICAgIHN3aXRjaCh0aGlzLnN0YXRlKXtcclxuICAgICAgICBjYXNlIFwidXBcIjpcclxuICAgICAgICAgIGxldCB1cCA9IHRoaXMuc29ydFNlcnZpY2UuZ2V0QXNjSWNvbih0aGlzLmNvbHVtbk5hbWUpO1xyXG4gICAgICAgICAgc3Bhbkljb24uaW5zZXJ0QWRqYWNlbnRIVE1MKCdiZWZvcmVlbmQnLCB1cCk7XHJcbiAgICAgICAgICBkaXZIZWFkZXIuc2V0QXR0cmlidXRlKFwic3RhdGVcIix0aGlzLnN0YXRlKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgXCJkb3duXCI6XHJcbiAgICAgICAgICBsZXQgZG93biA9IHRoaXMuc29ydFNlcnZpY2UuZ2V0RGVzY0ljb24odGhpcy5jb2x1bW5OYW1lKTtcclxuICAgICAgICAgIHNwYW5JY29uLmluc2VydEFkamFjZW50SFRNTCgnYmVmb3JlZW5kJywgZG93bik7XHJcbiAgICAgICAgICBkaXZIZWFkZXIuc2V0QXR0cmlidXRlKFwic3RhdGVcIix0aGlzLnN0YXRlKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgICBsZXQgZGVmYXVsdEljb24gPSB0aGlzLnNvcnRTZXJ2aWNlLmdldERlZmF1bHRJY29uKHRoaXMuY29sdW1uTmFtZSk7XHJcbiAgICAgICAgICBzcGFuSWNvbi5pbnNlcnRBZGphY2VudEhUTUwoJ2JlZm9yZWVuZCcsIGRlZmF1bHRJY29uKTtcclxuICAgICAgICAgIGRpdkhlYWRlci5zZXRBdHRyaWJ1dGUoXCJzdGF0ZVwiLHRoaXMuc3RhdGUpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG59XHJcbiJdfQ==