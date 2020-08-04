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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRlci1yb3cuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXJlc3VsdGFibGUvY29tcG9uZW50cy9keGMtaGVhZGVyLXJvdy9keGMtaGVhZGVyLXJvdy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLHVCQUF1QixFQUFFLGlCQUFpQixFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3RGLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSw2QkFBNkIsQ0FBQztBQVMxRCxNQUFNLE9BQU8scUJBQXFCOzs7O0lBWWhDLFlBQW9CLFdBQXdCO1FBQXhCLGdCQUFXLEdBQVgsV0FBVyxDQUFhO0lBQUUsQ0FBQzs7OztJQUUvQyxlQUFlO1FBQ2IsSUFBSSxDQUFDLFdBQVcsRUFBRSxDQUFDO1FBQ25CLElBQUksQ0FBQyxRQUFRLEVBQUUsQ0FBQztJQUNsQixDQUFDOzs7Ozs7SUFHTyxRQUFRO1FBQ2QsSUFBRyxJQUFJLENBQUMsVUFBVSxFQUFDOztnQkFDYixTQUFTLEdBQUcsUUFBUSxDQUFDLGNBQWMsQ0FBQyxVQUFVLElBQUksQ0FBQyxVQUFVLElBQUksSUFBSSxDQUFDLGVBQWUsRUFBRSxDQUFDO1lBQzVGLFNBQVMsQ0FBQyxLQUFLLENBQUMsTUFBTSxHQUFHLFNBQVMsQ0FBQztZQUNuQyxTQUFTLENBQUMsS0FBSyxDQUFDLEtBQUssR0FBRyxhQUFhLENBQUM7U0FDdkM7SUFDSCxDQUFDOzs7OztJQUdELFdBQVc7UUFDVCxJQUFHLElBQUksQ0FBQyxVQUFVLEVBQUM7O2dCQUNiLFNBQVMsR0FBRyxRQUFRLENBQUMsY0FBYyxDQUFDLFVBQVUsSUFBSSxDQUFDLFVBQVUsSUFBSSxJQUFJLENBQUMsZUFBZSxFQUFFLENBQUM7O2dCQUN4RixRQUFRLEdBQUcsUUFBUSxDQUFDLGNBQWMsQ0FBQyxZQUFZLElBQUksQ0FBQyxVQUFVLElBQUksSUFBSSxDQUFDLGVBQWUsRUFBRSxDQUFDO1lBQzdGLFFBQU8sSUFBSSxDQUFDLEtBQUssRUFBQztnQkFDaEIsS0FBSyxJQUFJOzt3QkFDSCxFQUFFLEdBQUcsSUFBSSxDQUFDLFdBQVcsQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLFVBQVUsQ0FBQztvQkFDckQsUUFBUSxDQUFDLGtCQUFrQixDQUFDLFdBQVcsRUFBRSxFQUFFLENBQUMsQ0FBQztvQkFDN0MsU0FBUyxDQUFDLFlBQVksQ0FBQyxPQUFPLEVBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO29CQUMzQyxNQUFNO2dCQUNSLEtBQUssTUFBTTs7d0JBQ0wsSUFBSSxHQUFHLElBQUksQ0FBQyxXQUFXLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxVQUFVLENBQUM7b0JBQ3hELFFBQVEsQ0FBQyxrQkFBa0IsQ0FBQyxXQUFXLEVBQUUsSUFBSSxDQUFDLENBQUM7b0JBQy9DLFNBQVMsQ0FBQyxZQUFZLENBQUMsT0FBTyxFQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztvQkFDM0MsTUFBTTtnQkFDUjs7d0JBQ00sV0FBVyxHQUFHLElBQUksQ0FBQyxXQUFXLENBQUMsY0FBYyxDQUFDLElBQUksQ0FBQyxVQUFVLENBQUM7b0JBQ2xFLFFBQVEsQ0FBQyxrQkFBa0IsQ0FBQyxXQUFXLEVBQUUsV0FBVyxDQUFDLENBQUM7b0JBQ3RELFNBQVMsQ0FBQyxZQUFZLENBQUMsT0FBTyxFQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztvQkFDM0MsTUFBTTthQUNUO1NBQ0Y7SUFDSCxDQUFDOzs7WUExREYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxJQUFJO2dCQUNkLFFBQVEsRUFBRSxzTEFBc0w7Z0JBQ2hNLGVBQWUsRUFBRSx1QkFBdUIsQ0FBQyxPQUFPO2dCQUNoRCxhQUFhLEVBQUUsaUJBQWlCLENBQUMsSUFBSTtnQkFDckMsU0FBUyxFQUFDLENBQUMsV0FBVyxDQUFDO2FBQ3hCOzs7O1lBUlEsV0FBVzs7OztJQVdsQiwyQ0FBa0I7O0lBQ2xCLDJDQUFtQjs7SUFFbkIsNENBQW9COztJQUNwQix3Q0FBZ0I7O0lBQ2hCLHlDQUFpQjs7SUFFakIsc0NBQWM7O0lBQ2QsZ0RBQXFCOzs7OztJQUVULDRDQUFnQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksIFZpZXdFbmNhcHN1bGF0aW9uIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFNvcnRTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvc29ydC5zZXJ2aWNlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAndGgnLFxyXG4gIHRlbXBsYXRlOiBgPGRpdiBvcmRlcmluZz1cInt7aXNTb3J0YWJsZX19XCIgaWQ9XCJoZWFkZXIte3tjb2x1bW5OYW1lfX0te3twYXJlbnRDbGFzc05hbWV9fVwiPnt7Y29sdW1uTmFtZX19IDxzcGFuIGlkPVwiaWNvblNvcnQte3tjb2x1bW5OYW1lfX0te3twYXJlbnRDbGFzc05hbWV9fVwiICpuZ0lmPVwiaXNTb3J0YWJsZVwiPjwvc3Bhbj48L2Rpdj5gLFxyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuRGVmYXVsdCxcclxuICBlbmNhcHN1bGF0aW9uOiBWaWV3RW5jYXBzdWxhdGlvbi5Ob25lLFxyXG4gIHByb3ZpZGVyczpbU29ydFNlcnZpY2VdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNIZWFkZXJSb3dDb21wb25lbnQge1xyXG5cclxuICBjb2x1bW5OYW1lOnN0cmluZztcclxuICBpc1NvcnRhYmxlOmJvb2xlYW47XHJcblxyXG4gIGRlZmF1bHRTb3J0OiBzdHJpbmc7XHJcbiAgYXNjU29ydDogc3RyaW5nO1xyXG4gIGRlc2NTb3J0OiBzdHJpbmc7XHJcblxyXG4gIHN0YXRlOiBzdHJpbmc7XHJcbiAgcGFyZW50Q2xhc3NOYW1lOiBhbnk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgc29ydFNlcnZpY2U6IFNvcnRTZXJ2aWNlKXt9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpe1xyXG4gICAgdGhpcy5zZXRTb3J0SWNvbigpO1xyXG4gICAgdGhpcy5zZXRTdHlsZSgpO1xyXG4gIH1cclxuXHJcbiAgLyoqIFNldCBzdHlsZSBmb3Igc29ydCBoZWFkZXIgKi9cclxuICBwcml2YXRlIHNldFN0eWxlKCl7XHJcbiAgICBpZih0aGlzLmlzU29ydGFibGUpe1xyXG4gICAgICBsZXQgZGl2SGVhZGVyID0gZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoYGhlYWRlci0ke3RoaXMuY29sdW1uTmFtZX0tJHt0aGlzLnBhcmVudENsYXNzTmFtZX1gKTtcclxuICAgICAgZGl2SGVhZGVyLnN0eWxlLmN1cnNvciA9IFwicG9pbnRlclwiO1xyXG4gICAgICBkaXZIZWFkZXIuc3R5bGUud2lkdGggPSBcImZpdC1jb250ZW50XCI7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvKiogUGFpbnQgaWNvbiBmb3Igc29ydGluZyBkZXBlbmRpbmcgb24gaGVhZGVyIHN0YXRlICh1cCBmb3IgYXNjLCBkb3duIGZvciBkZXNjIGFuZCBkZWZhdWx0KSAqL1xyXG4gIHNldFNvcnRJY29uKCl7XHJcbiAgICBpZih0aGlzLmlzU29ydGFibGUpe1xyXG4gICAgICBsZXQgZGl2SGVhZGVyID0gZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoYGhlYWRlci0ke3RoaXMuY29sdW1uTmFtZX0tJHt0aGlzLnBhcmVudENsYXNzTmFtZX1gKTtcclxuICAgICAgbGV0IHNwYW5JY29uID0gZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoYGljb25Tb3J0LSR7dGhpcy5jb2x1bW5OYW1lfS0ke3RoaXMucGFyZW50Q2xhc3NOYW1lfWApO1xyXG4gICAgICBzd2l0Y2godGhpcy5zdGF0ZSl7XHJcbiAgICAgICAgY2FzZSBcInVwXCI6XHJcbiAgICAgICAgICBsZXQgdXAgPSB0aGlzLnNvcnRTZXJ2aWNlLmdldEFzY0ljb24odGhpcy5jb2x1bW5OYW1lKTtcclxuICAgICAgICAgIHNwYW5JY29uLmluc2VydEFkamFjZW50SFRNTCgnYmVmb3JlZW5kJywgdXApO1xyXG4gICAgICAgICAgZGl2SGVhZGVyLnNldEF0dHJpYnV0ZShcInN0YXRlXCIsdGhpcy5zdGF0ZSk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIFwiZG93blwiOlxyXG4gICAgICAgICAgbGV0IGRvd24gPSB0aGlzLnNvcnRTZXJ2aWNlLmdldERlc2NJY29uKHRoaXMuY29sdW1uTmFtZSk7XHJcbiAgICAgICAgICBzcGFuSWNvbi5pbnNlcnRBZGphY2VudEhUTUwoJ2JlZm9yZWVuZCcsIGRvd24pO1xyXG4gICAgICAgICAgZGl2SGVhZGVyLnNldEF0dHJpYnV0ZShcInN0YXRlXCIsdGhpcy5zdGF0ZSk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgbGV0IGRlZmF1bHRJY29uID0gdGhpcy5zb3J0U2VydmljZS5nZXREZWZhdWx0SWNvbih0aGlzLmNvbHVtbk5hbWUpO1xyXG4gICAgICAgICAgc3Bhbkljb24uaW5zZXJ0QWRqYWNlbnRIVE1MKCdiZWZvcmVlbmQnLCBkZWZhdWx0SWNvbik7XHJcbiAgICAgICAgICBkaXZIZWFkZXIuc2V0QXR0cmlidXRlKFwic3RhdGVcIix0aGlzLnN0YXRlKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=