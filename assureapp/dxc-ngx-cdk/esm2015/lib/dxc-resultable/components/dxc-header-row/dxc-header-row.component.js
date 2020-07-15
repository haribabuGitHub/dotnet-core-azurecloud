/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/components/dxc-header-row/dxc-header-row.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, ChangeDetectionStrategy, ViewEncapsulation } from '@angular/core';
import { SortService } from '../../services/sort.service';
export class DxcHeaderRowComponent {
    /**
     * @param {?} sortService
     */
    constructor(sortService) {
        this.sortService = sortService;
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.setSortIcon();
        this.setStyle();
    }
    /**
     * Set style for sort header
     * @private
     * @return {?}
     */
    setStyle() {
        if (this.isSortable) {
            /** @type {?} */
            let divHeader = document.getElementById(`header-${this.columnName}-${this.parentClassName}`);
            divHeader.style.cursor = "pointer";
            divHeader.style.width = "fit-content";
        }
    }
    /**
     * Paint icon for sorting depending on header state (up for asc, down for desc and default)
     * @return {?}
     */
    setSortIcon() {
        if (this.isSortable) {
            /** @type {?} */
            let divHeader = document.getElementById(`header-${this.columnName}-${this.parentClassName}`);
            /** @type {?} */
            let spanIcon = document.getElementById(`iconSort-${this.columnName}-${this.parentClassName}`);
            switch (this.state) {
                case "up":
                    /** @type {?} */
                    let up = this.sortService.getAscIcon(this.columnName);
                    spanIcon.insertAdjacentHTML('beforeend', up);
                    divHeader.setAttribute("state", this.state);
                    break;
                case "down":
                    /** @type {?} */
                    let down = this.sortService.getDescIcon(this.columnName);
                    spanIcon.insertAdjacentHTML('beforeend', down);
                    divHeader.setAttribute("state", this.state);
                    break;
                default:
                    /** @type {?} */
                    let defaultIcon = this.sortService.getDefaultIcon(this.columnName);
                    spanIcon.insertAdjacentHTML('beforeend', defaultIcon);
                    divHeader.setAttribute("state", this.state);
                    break;
            }
        }
    }
}
DxcHeaderRowComponent.decorators = [
    { type: Component, args: [{
                selector: 'th',
                template: `<div ordering="{{isSortable}}" id="header-{{columnName}}-{{parentClassName}}">{{columnName}} <span id="iconSort-{{columnName}}-{{parentClassName}}" *ngIf="isSortable"></span></div>`,
                changeDetection: ChangeDetectionStrategy.Default,
                encapsulation: ViewEncapsulation.None,
                providers: [SortService]
            }] }
];
/** @nocollapse */
DxcHeaderRowComponent.ctorParameters = () => [
    { type: SortService }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRlci1yb3cuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1yZXN1bHRhYmxlL2NvbXBvbmVudHMvZHhjLWhlYWRlci1yb3cvZHhjLWhlYWRlci1yb3cuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSx1QkFBdUIsRUFBRSxpQkFBaUIsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN0RixPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sNkJBQTZCLENBQUM7QUFTMUQsTUFBTSxPQUFPLHFCQUFxQjs7OztJQVloQyxZQUFvQixXQUF3QjtRQUF4QixnQkFBVyxHQUFYLFdBQVcsQ0FBYTtJQUFFLENBQUM7Ozs7SUFFL0MsZUFBZTtRQUNiLElBQUksQ0FBQyxXQUFXLEVBQUUsQ0FBQztRQUNuQixJQUFJLENBQUMsUUFBUSxFQUFFLENBQUM7SUFDbEIsQ0FBQzs7Ozs7O0lBR08sUUFBUTtRQUNkLElBQUcsSUFBSSxDQUFDLFVBQVUsRUFBQzs7Z0JBQ2IsU0FBUyxHQUFHLFFBQVEsQ0FBQyxjQUFjLENBQUMsVUFBVSxJQUFJLENBQUMsVUFBVSxJQUFJLElBQUksQ0FBQyxlQUFlLEVBQUUsQ0FBQztZQUM1RixTQUFTLENBQUMsS0FBSyxDQUFDLE1BQU0sR0FBRyxTQUFTLENBQUM7WUFDbkMsU0FBUyxDQUFDLEtBQUssQ0FBQyxLQUFLLEdBQUcsYUFBYSxDQUFDO1NBQ3ZDO0lBQ0gsQ0FBQzs7Ozs7SUFHRCxXQUFXO1FBQ1QsSUFBRyxJQUFJLENBQUMsVUFBVSxFQUFDOztnQkFDYixTQUFTLEdBQUcsUUFBUSxDQUFDLGNBQWMsQ0FBQyxVQUFVLElBQUksQ0FBQyxVQUFVLElBQUksSUFBSSxDQUFDLGVBQWUsRUFBRSxDQUFDOztnQkFDeEYsUUFBUSxHQUFHLFFBQVEsQ0FBQyxjQUFjLENBQUMsWUFBWSxJQUFJLENBQUMsVUFBVSxJQUFJLElBQUksQ0FBQyxlQUFlLEVBQUUsQ0FBQztZQUM3RixRQUFPLElBQUksQ0FBQyxLQUFLLEVBQUM7Z0JBQ2hCLEtBQUssSUFBSTs7d0JBQ0gsRUFBRSxHQUFHLElBQUksQ0FBQyxXQUFXLENBQUMsVUFBVSxDQUFDLElBQUksQ0FBQyxVQUFVLENBQUM7b0JBQ3JELFFBQVEsQ0FBQyxrQkFBa0IsQ0FBQyxXQUFXLEVBQUUsRUFBRSxDQUFDLENBQUM7b0JBQzdDLFNBQVMsQ0FBQyxZQUFZLENBQUMsT0FBTyxFQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztvQkFDM0MsTUFBTTtnQkFDUixLQUFLLE1BQU07O3dCQUNMLElBQUksR0FBRyxJQUFJLENBQUMsV0FBVyxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsVUFBVSxDQUFDO29CQUN4RCxRQUFRLENBQUMsa0JBQWtCLENBQUMsV0FBVyxFQUFFLElBQUksQ0FBQyxDQUFDO29CQUMvQyxTQUFTLENBQUMsWUFBWSxDQUFDLE9BQU8sRUFBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7b0JBQzNDLE1BQU07Z0JBQ1I7O3dCQUNNLFdBQVcsR0FBRyxJQUFJLENBQUMsV0FBVyxDQUFDLGNBQWMsQ0FBQyxJQUFJLENBQUMsVUFBVSxDQUFDO29CQUNsRSxRQUFRLENBQUMsa0JBQWtCLENBQUMsV0FBVyxFQUFFLFdBQVcsQ0FBQyxDQUFDO29CQUN0RCxTQUFTLENBQUMsWUFBWSxDQUFDLE9BQU8sRUFBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7b0JBQzNDLE1BQU07YUFDVDtTQUNGO0lBQ0gsQ0FBQzs7O1lBMURGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsSUFBSTtnQkFDZCxRQUFRLEVBQUUsc0xBQXNMO2dCQUNoTSxlQUFlLEVBQUUsdUJBQXVCLENBQUMsT0FBTztnQkFDaEQsYUFBYSxFQUFFLGlCQUFpQixDQUFDLElBQUk7Z0JBQ3JDLFNBQVMsRUFBQyxDQUFDLFdBQVcsQ0FBQzthQUN4Qjs7OztZQVJRLFdBQVc7Ozs7SUFXbEIsMkNBQWtCOztJQUNsQiwyQ0FBbUI7O0lBRW5CLDRDQUFvQjs7SUFDcEIsd0NBQWdCOztJQUNoQix5Q0FBaUI7O0lBRWpCLHNDQUFjOztJQUNkLGdEQUFxQjs7Ozs7SUFFVCw0Q0FBZ0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIENoYW5nZURldGVjdGlvblN0cmF0ZWd5LCBWaWV3RW5jYXBzdWxhdGlvbiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBTb3J0U2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL3NvcnQuc2VydmljZSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ3RoJyxcclxuICB0ZW1wbGF0ZTogYDxkaXYgb3JkZXJpbmc9XCJ7e2lzU29ydGFibGV9fVwiIGlkPVwiaGVhZGVyLXt7Y29sdW1uTmFtZX19LXt7cGFyZW50Q2xhc3NOYW1lfX1cIj57e2NvbHVtbk5hbWV9fSA8c3BhbiBpZD1cImljb25Tb3J0LXt7Y29sdW1uTmFtZX19LXt7cGFyZW50Q2xhc3NOYW1lfX1cIiAqbmdJZj1cImlzU29ydGFibGVcIj48L3NwYW4+PC9kaXY+YCxcclxuICBjaGFuZ2VEZXRlY3Rpb246IENoYW5nZURldGVjdGlvblN0cmF0ZWd5LkRlZmF1bHQsXHJcbiAgZW5jYXBzdWxhdGlvbjogVmlld0VuY2Fwc3VsYXRpb24uTm9uZSxcclxuICBwcm92aWRlcnM6W1NvcnRTZXJ2aWNlXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjSGVhZGVyUm93Q29tcG9uZW50IHtcclxuXHJcbiAgY29sdW1uTmFtZTpzdHJpbmc7XHJcbiAgaXNTb3J0YWJsZTpib29sZWFuO1xyXG5cclxuICBkZWZhdWx0U29ydDogc3RyaW5nO1xyXG4gIGFzY1NvcnQ6IHN0cmluZztcclxuICBkZXNjU29ydDogc3RyaW5nO1xyXG5cclxuICBzdGF0ZTogc3RyaW5nO1xyXG4gIHBhcmVudENsYXNzTmFtZTogYW55O1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHNvcnRTZXJ2aWNlOiBTb3J0U2VydmljZSl7fVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKXtcclxuICAgIHRoaXMuc2V0U29ydEljb24oKTtcclxuICAgIHRoaXMuc2V0U3R5bGUoKTtcclxuICB9XHJcblxyXG4gIC8qKiBTZXQgc3R5bGUgZm9yIHNvcnQgaGVhZGVyICovXHJcbiAgcHJpdmF0ZSBzZXRTdHlsZSgpe1xyXG4gICAgaWYodGhpcy5pc1NvcnRhYmxlKXtcclxuICAgICAgbGV0IGRpdkhlYWRlciA9IGRvY3VtZW50LmdldEVsZW1lbnRCeUlkKGBoZWFkZXItJHt0aGlzLmNvbHVtbk5hbWV9LSR7dGhpcy5wYXJlbnRDbGFzc05hbWV9YCk7XHJcbiAgICAgIGRpdkhlYWRlci5zdHlsZS5jdXJzb3IgPSBcInBvaW50ZXJcIjtcclxuICAgICAgZGl2SGVhZGVyLnN0eWxlLndpZHRoID0gXCJmaXQtY29udGVudFwiO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLyoqIFBhaW50IGljb24gZm9yIHNvcnRpbmcgZGVwZW5kaW5nIG9uIGhlYWRlciBzdGF0ZSAodXAgZm9yIGFzYywgZG93biBmb3IgZGVzYyBhbmQgZGVmYXVsdCkgKi9cclxuICBzZXRTb3J0SWNvbigpe1xyXG4gICAgaWYodGhpcy5pc1NvcnRhYmxlKXtcclxuICAgICAgbGV0IGRpdkhlYWRlciA9IGRvY3VtZW50LmdldEVsZW1lbnRCeUlkKGBoZWFkZXItJHt0aGlzLmNvbHVtbk5hbWV9LSR7dGhpcy5wYXJlbnRDbGFzc05hbWV9YCk7XHJcbiAgICAgIGxldCBzcGFuSWNvbiA9IGRvY3VtZW50LmdldEVsZW1lbnRCeUlkKGBpY29uU29ydC0ke3RoaXMuY29sdW1uTmFtZX0tJHt0aGlzLnBhcmVudENsYXNzTmFtZX1gKTtcclxuICAgICAgc3dpdGNoKHRoaXMuc3RhdGUpe1xyXG4gICAgICAgIGNhc2UgXCJ1cFwiOlxyXG4gICAgICAgICAgbGV0IHVwID0gdGhpcy5zb3J0U2VydmljZS5nZXRBc2NJY29uKHRoaXMuY29sdW1uTmFtZSk7XHJcbiAgICAgICAgICBzcGFuSWNvbi5pbnNlcnRBZGphY2VudEhUTUwoJ2JlZm9yZWVuZCcsIHVwKTtcclxuICAgICAgICAgIGRpdkhlYWRlci5zZXRBdHRyaWJ1dGUoXCJzdGF0ZVwiLHRoaXMuc3RhdGUpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSBcImRvd25cIjpcclxuICAgICAgICAgIGxldCBkb3duID0gdGhpcy5zb3J0U2VydmljZS5nZXREZXNjSWNvbih0aGlzLmNvbHVtbk5hbWUpO1xyXG4gICAgICAgICAgc3Bhbkljb24uaW5zZXJ0QWRqYWNlbnRIVE1MKCdiZWZvcmVlbmQnLCBkb3duKTtcclxuICAgICAgICAgIGRpdkhlYWRlci5zZXRBdHRyaWJ1dGUoXCJzdGF0ZVwiLHRoaXMuc3RhdGUpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgIGxldCBkZWZhdWx0SWNvbiA9IHRoaXMuc29ydFNlcnZpY2UuZ2V0RGVmYXVsdEljb24odGhpcy5jb2x1bW5OYW1lKTtcclxuICAgICAgICAgIHNwYW5JY29uLmluc2VydEFkamFjZW50SFRNTCgnYmVmb3JlZW5kJywgZGVmYXVsdEljb24pO1xyXG4gICAgICAgICAgZGl2SGVhZGVyLnNldEF0dHJpYnV0ZShcInN0YXRlXCIsdGhpcy5zdGF0ZSk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbn1cclxuIl19