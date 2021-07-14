import { Component, ChangeDetectionStrategy, ViewEncapsulation, ElementRef, } from "@angular/core";
import { SortService } from "../../services/sort.service";
export class DxcHeaderRowComponent {
    constructor(sortService, elementRef) {
        this.sortService = sortService;
        this.elementRef = elementRef;
    }
    ngAfterViewInit() {
        this.setSortIcon();
    }
    /** Paint icon for sorting depending on header state (up for asc, down for desc and default) */
    setSortIcon() {
        if (this.isSortable) {
            let divHeader = this.elementRef.nativeElement;
            let spanIcon = divHeader.getElementsByTagName("span")[0];
            switch (this.state) {
                case "up":
                    let up = this.sortService.getAscIcon(this.columnName);
                    spanIcon.insertAdjacentHTML("beforeend", up);
                    divHeader.setAttribute("state", this.state);
                    break;
                case "down":
                    let down = this.sortService.getDescIcon(this.columnName);
                    spanIcon.insertAdjacentHTML("beforeend", down);
                    divHeader.setAttribute("state", this.state);
                    break;
                default:
                    let defaultIcon = this.sortService.getDefaultIcon(this.columnName);
                    spanIcon.insertAdjacentHTML("beforeend", defaultIcon);
                    divHeader.setAttribute("state", this.state);
                    break;
            }
        }
    }
}
DxcHeaderRowComponent.decorators = [
    { type: Component, args: [{
                selector: "th",
                template: `<div
    ordering="{{ isSortable }}"
    id="header-{{ columnName }}-{{ parentClassName }}"
    propertyname="{{ propertyName }}"
    [ngClass]="[isSortable ? 'isSortable' : '']"
  >
    {{ columnName }}
    <span
      id="iconSort-{{ columnName }}-{{ parentClassName }}"
      *ngIf="isSortable"
      [tabIndex]="tabIndexValue"
    ></span>
  </div>`,
                changeDetection: ChangeDetectionStrategy.Default,
                encapsulation: ViewEncapsulation.None,
                providers: [SortService],
                styles: [".isSortable{cursor:pointer;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content}.isSortable svg{fill:var(--table-headerFontColor)}"]
            },] }
];
DxcHeaderRowComponent.ctorParameters = () => [
    { type: SortService },
    { type: ElementRef }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRlci1yb3cuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtcmVzdWx0YWJsZS9jb21wb25lbnRzL2R4Yy1oZWFkZXItcm93L2R4Yy1oZWFkZXItcm93LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULHVCQUF1QixFQUN2QixpQkFBaUIsRUFDakIsVUFBVSxHQUNYLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSw2QkFBNkIsQ0FBQztBQXNCMUQsTUFBTSxPQUFPLHFCQUFxQjtJQWFoQyxZQUNVLFdBQXdCLEVBQ3pCLFVBQXNCO1FBRHJCLGdCQUFXLEdBQVgsV0FBVyxDQUFhO1FBQ3pCLGVBQVUsR0FBVixVQUFVLENBQVk7SUFDNUIsQ0FBQztJQUVKLGVBQWU7UUFDYixJQUFJLENBQUMsV0FBVyxFQUFFLENBQUM7SUFDckIsQ0FBQztJQUVELCtGQUErRjtJQUMvRixXQUFXO1FBQ1QsSUFBSSxJQUFJLENBQUMsVUFBVSxFQUFFO1lBQ25CLElBQUksU0FBUyxHQUFHLElBQUksQ0FBQyxVQUFVLENBQUMsYUFBYSxDQUFDO1lBQzlDLElBQUksUUFBUSxHQUFJLFNBQXlCLENBQUMsb0JBQW9CLENBQUMsTUFBTSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUM7WUFDMUUsUUFBUSxJQUFJLENBQUMsS0FBSyxFQUFFO2dCQUNsQixLQUFLLElBQUk7b0JBQ1AsSUFBSSxFQUFFLEdBQUcsSUFBSSxDQUFDLFdBQVcsQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLFVBQVUsQ0FBQyxDQUFDO29CQUN0RCxRQUFRLENBQUMsa0JBQWtCLENBQUMsV0FBVyxFQUFFLEVBQUUsQ0FBQyxDQUFDO29CQUM3QyxTQUFTLENBQUMsWUFBWSxDQUFDLE9BQU8sRUFBRSxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7b0JBQzVDLE1BQU07Z0JBQ1IsS0FBSyxNQUFNO29CQUNULElBQUksSUFBSSxHQUFHLElBQUksQ0FBQyxXQUFXLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxVQUFVLENBQUMsQ0FBQztvQkFDekQsUUFBUSxDQUFDLGtCQUFrQixDQUFDLFdBQVcsRUFBRSxJQUFJLENBQUMsQ0FBQztvQkFDL0MsU0FBUyxDQUFDLFlBQVksQ0FBQyxPQUFPLEVBQUUsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO29CQUM1QyxNQUFNO2dCQUNSO29CQUNFLElBQUksV0FBVyxHQUFHLElBQUksQ0FBQyxXQUFXLENBQUMsY0FBYyxDQUFDLElBQUksQ0FBQyxVQUFVLENBQUMsQ0FBQztvQkFDbkUsUUFBUSxDQUFDLGtCQUFrQixDQUFDLFdBQVcsRUFBRSxXQUFXLENBQUMsQ0FBQztvQkFDdEQsU0FBUyxDQUFDLFlBQVksQ0FBQyxPQUFPLEVBQUUsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO29CQUM1QyxNQUFNO2FBQ1Q7U0FDRjtJQUNILENBQUM7OztZQWpFRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLElBQUk7Z0JBQ2QsUUFBUSxFQUFFOzs7Ozs7Ozs7Ozs7U0FZSDtnQkFFUCxlQUFlLEVBQUUsdUJBQXVCLENBQUMsT0FBTztnQkFDaEQsYUFBYSxFQUFFLGlCQUFpQixDQUFDLElBQUk7Z0JBQ3JDLFNBQVMsRUFBRSxDQUFDLFdBQVcsQ0FBQzs7YUFDekI7OztZQXJCUSxXQUFXO1lBRmxCLFVBQVUiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSxcclxuICBWaWV3RW5jYXBzdWxhdGlvbixcclxuICBFbGVtZW50UmVmLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IFNvcnRTZXJ2aWNlIH0gZnJvbSBcIi4uLy4uL3NlcnZpY2VzL3NvcnQuc2VydmljZVwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwidGhcIixcclxuICB0ZW1wbGF0ZTogYDxkaXZcclxuICAgIG9yZGVyaW5nPVwie3sgaXNTb3J0YWJsZSB9fVwiXHJcbiAgICBpZD1cImhlYWRlci17eyBjb2x1bW5OYW1lIH19LXt7IHBhcmVudENsYXNzTmFtZSB9fVwiXHJcbiAgICBwcm9wZXJ0eW5hbWU9XCJ7eyBwcm9wZXJ0eU5hbWUgfX1cIlxyXG4gICAgW25nQ2xhc3NdPVwiW2lzU29ydGFibGUgPyAnaXNTb3J0YWJsZScgOiAnJ11cIlxyXG4gID5cclxuICAgIHt7IGNvbHVtbk5hbWUgfX1cclxuICAgIDxzcGFuXHJcbiAgICAgIGlkPVwiaWNvblNvcnQte3sgY29sdW1uTmFtZSB9fS17eyBwYXJlbnRDbGFzc05hbWUgfX1cIlxyXG4gICAgICAqbmdJZj1cImlzU29ydGFibGVcIlxyXG4gICAgICBbdGFiSW5kZXhdPVwidGFiSW5kZXhWYWx1ZVwiXHJcbiAgICA+PC9zcGFuPlxyXG4gIDwvZGl2PmAsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy1oZWFkZXItcm93LWNvbXBvbmVudC5zY3NzXCJdLFxyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuRGVmYXVsdCxcclxuICBlbmNhcHN1bGF0aW9uOiBWaWV3RW5jYXBzdWxhdGlvbi5Ob25lLFxyXG4gIHByb3ZpZGVyczogW1NvcnRTZXJ2aWNlXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0hlYWRlclJvd0NvbXBvbmVudCB7XHJcbiAgY29sdW1uTmFtZTogc3RyaW5nO1xyXG4gIGlzU29ydGFibGU6IGJvb2xlYW47XHJcbiAgdGFiSW5kZXhWYWx1ZTogbnVtYmVyO1xyXG5cclxuICBkZWZhdWx0U29ydDogc3RyaW5nO1xyXG4gIGFzY1NvcnQ6IHN0cmluZztcclxuICBkZXNjU29ydDogc3RyaW5nO1xyXG5cclxuICBzdGF0ZTogc3RyaW5nO1xyXG4gIHBhcmVudENsYXNzTmFtZTogYW55O1xyXG4gIHByb3BlcnR5TmFtZTogc3RyaW5nO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgc29ydFNlcnZpY2U6IFNvcnRTZXJ2aWNlLFxyXG4gICAgcHVibGljIGVsZW1lbnRSZWY6IEVsZW1lbnRSZWZcclxuICApIHt9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMuc2V0U29ydEljb24oKTtcclxuICB9XHJcblxyXG4gIC8qKiBQYWludCBpY29uIGZvciBzb3J0aW5nIGRlcGVuZGluZyBvbiBoZWFkZXIgc3RhdGUgKHVwIGZvciBhc2MsIGRvd24gZm9yIGRlc2MgYW5kIGRlZmF1bHQpICovXHJcbiAgc2V0U29ydEljb24oKSB7XHJcbiAgICBpZiAodGhpcy5pc1NvcnRhYmxlKSB7XHJcbiAgICAgIGxldCBkaXZIZWFkZXIgPSB0aGlzLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudDtcclxuICAgICAgbGV0IHNwYW5JY29uID0gKGRpdkhlYWRlciBhcyBIVE1MRWxlbWVudCkuZ2V0RWxlbWVudHNCeVRhZ05hbWUoXCJzcGFuXCIpWzBdO1xyXG4gICAgICBzd2l0Y2ggKHRoaXMuc3RhdGUpIHtcclxuICAgICAgICBjYXNlIFwidXBcIjpcclxuICAgICAgICAgIGxldCB1cCA9IHRoaXMuc29ydFNlcnZpY2UuZ2V0QXNjSWNvbih0aGlzLmNvbHVtbk5hbWUpO1xyXG4gICAgICAgICAgc3Bhbkljb24uaW5zZXJ0QWRqYWNlbnRIVE1MKFwiYmVmb3JlZW5kXCIsIHVwKTtcclxuICAgICAgICAgIGRpdkhlYWRlci5zZXRBdHRyaWJ1dGUoXCJzdGF0ZVwiLCB0aGlzLnN0YXRlKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgXCJkb3duXCI6XHJcbiAgICAgICAgICBsZXQgZG93biA9IHRoaXMuc29ydFNlcnZpY2UuZ2V0RGVzY0ljb24odGhpcy5jb2x1bW5OYW1lKTtcclxuICAgICAgICAgIHNwYW5JY29uLmluc2VydEFkamFjZW50SFRNTChcImJlZm9yZWVuZFwiLCBkb3duKTtcclxuICAgICAgICAgIGRpdkhlYWRlci5zZXRBdHRyaWJ1dGUoXCJzdGF0ZVwiLCB0aGlzLnN0YXRlKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgICBsZXQgZGVmYXVsdEljb24gPSB0aGlzLnNvcnRTZXJ2aWNlLmdldERlZmF1bHRJY29uKHRoaXMuY29sdW1uTmFtZSk7XHJcbiAgICAgICAgICBzcGFuSWNvbi5pbnNlcnRBZGphY2VudEhUTUwoXCJiZWZvcmVlbmRcIiwgZGVmYXVsdEljb24pO1xyXG4gICAgICAgICAgZGl2SGVhZGVyLnNldEF0dHJpYnV0ZShcInN0YXRlXCIsIHRoaXMuc3RhdGUpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19