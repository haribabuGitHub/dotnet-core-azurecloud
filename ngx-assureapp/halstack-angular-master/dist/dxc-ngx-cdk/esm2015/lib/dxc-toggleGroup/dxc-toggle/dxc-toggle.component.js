import { Component, Input, Output, EventEmitter, HostBinding, ContentChildren, QueryList, ChangeDetectorRef, } from "@angular/core";
import { DxcToggleIconComponent } from "../dxc-toggle-icon/dxc-toggle-icon.component";
import { ToggleGroupService } from "../services/toggleGroup.service";
export class DxcToggleComponent {
    constructor(service, cdRef) {
        this.service = service;
        this.cdRef = cdRef;
        this.onClick = new EventEmitter();
        this.selected = false;
        this.tabIndexValue = 0;
        this.service.tabIndexValue.subscribe((value) => {
            if (value) {
                this.tabIndexValue = value;
            }
        });
    }
    get valid() {
        return this.selected;
    }
    ngAfterViewInit() {
        if (this.dxcToggleIcon.length !== 0) {
            this.label = null;
            this.cdRef.detectChanges();
        }
    }
    ngOnInit() { }
    onClickHandler() {
        this.service.setSelected(this.value);
    }
    ngOnChanges() {
        this.service.values.subscribe((values) => {
            if (values && values.includes(this.value) && this.selected === false) {
                this.selected = true;
            }
            else if (values &&
                !values.includes(this.value) &&
                this.selected === true) {
                this.selected = false;
            }
        });
    }
}
DxcToggleComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-toggle",
                template: "<div class=\"toggleContent\" (click)=\"onClickHandler()\" [tabIndex]=\"tabIndexValue\">\r\n  <!-- <img class=\"icon\" [src]=\"iconSrc\" *ngIf=\"iconSrc\" /> -->\r\n  <ng-content select=\"dxc-toggle-icon\"></ng-content>\r\n  <span class=\"label\" *ngIf=\"label\"> {{ label }} </span>\r\n</div>\r\n",
                providers: []
            },] }
];
DxcToggleComponent.ctorParameters = () => [
    { type: ToggleGroupService },
    { type: ChangeDetectorRef }
];
DxcToggleComponent.propDecorators = {
    label: [{ type: Input }],
    value: [{ type: Input }],
    onClick: [{ type: Output }],
    valid: [{ type: HostBinding, args: ["class.selected",] }],
    dxcToggleIcon: [{ type: ContentChildren, args: [DxcToggleIconComponent,] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRvZ2dsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy10b2dnbGVHcm91cC9keGMtdG9nZ2xlL2R4Yy10b2dnbGUuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUNYLGVBQWUsRUFDZixTQUFTLEVBQ1QsaUJBQWlCLEdBQ2xCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxzQkFBc0IsRUFBRSxNQUFNLDhDQUE4QyxDQUFDO0FBQ3RGLE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLGlDQUFpQyxDQUFDO0FBT3JFLE1BQU0sT0FBTyxrQkFBa0I7SUFlN0IsWUFDVSxPQUEyQixFQUMzQixLQUF3QjtRQUR4QixZQUFPLEdBQVAsT0FBTyxDQUFvQjtRQUMzQixVQUFLLEdBQUwsS0FBSyxDQUFtQjtRQWRqQixZQUFPLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFTdEUsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUMxQixrQkFBYSxHQUFXLENBQUMsQ0FBQztRQU14QixJQUFJLENBQUMsT0FBTyxDQUFDLGFBQWEsQ0FBQyxTQUFTLENBQUMsQ0FBQyxLQUFLLEVBQUUsRUFBRTtZQUM3QyxJQUFJLEtBQUssRUFBRTtnQkFDVCxJQUFJLENBQUMsYUFBYSxHQUFHLEtBQUssQ0FBQzthQUM1QjtRQUNILENBQUMsQ0FBQyxDQUFDO0lBQ0wsQ0FBQztJQW5CRCxJQUFtQyxLQUFLO1FBQ3RDLE9BQU8sSUFBSSxDQUFDLFFBQVEsQ0FBQztJQUN2QixDQUFDO0lBbUJELGVBQWU7UUFDYixJQUFJLElBQUksQ0FBQyxhQUFhLENBQUMsTUFBTSxLQUFLLENBQUMsRUFBRTtZQUNuQyxJQUFJLENBQUMsS0FBSyxHQUFHLElBQUksQ0FBQztZQUNsQixJQUFJLENBQUMsS0FBSyxDQUFDLGFBQWEsRUFBRSxDQUFDO1NBQzVCO0lBQ0gsQ0FBQztJQUVELFFBQVEsS0FBSSxDQUFDO0lBRWIsY0FBYztRQUNaLElBQUksQ0FBQyxPQUFPLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUN2QyxDQUFDO0lBRUQsV0FBVztRQUNULElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLFNBQVMsQ0FBQyxDQUFDLE1BQU0sRUFBRSxFQUFFO1lBQ3ZDLElBQUksTUFBTSxJQUFJLE1BQU0sQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxJQUFJLElBQUksQ0FBQyxRQUFRLEtBQUssS0FBSyxFQUFFO2dCQUNwRSxJQUFJLENBQUMsUUFBUSxHQUFHLElBQUksQ0FBQzthQUN0QjtpQkFBTSxJQUNMLE1BQU07Z0JBQ04sQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUM7Z0JBQzVCLElBQUksQ0FBQyxRQUFRLEtBQUssSUFBSSxFQUN0QjtnQkFDQSxJQUFJLENBQUMsUUFBUSxHQUFHLEtBQUssQ0FBQzthQUN2QjtRQUNILENBQUMsQ0FBQyxDQUFDO0lBQ0wsQ0FBQzs7O1lBeERGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsWUFBWTtnQkFDdEIsb1RBQTBDO2dCQUMxQyxTQUFTLEVBQUUsRUFBRTthQUNkOzs7WUFOUSxrQkFBa0I7WUFIekIsaUJBQWlCOzs7b0JBV2hCLEtBQUs7b0JBQ0wsS0FBSztzQkFDTCxNQUFNO29CQUVOLFdBQVcsU0FBQyxnQkFBZ0I7NEJBSTVCLGVBQWUsU0FBQyxzQkFBc0IiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBDb250ZW50Q2hpbGRyZW4sXHJcbiAgUXVlcnlMaXN0LFxyXG4gIENoYW5nZURldGVjdG9yUmVmLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IER4Y1RvZ2dsZUljb25Db21wb25lbnQgfSBmcm9tIFwiLi4vZHhjLXRvZ2dsZS1pY29uL2R4Yy10b2dnbGUtaWNvbi5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgVG9nZ2xlR3JvdXBTZXJ2aWNlIH0gZnJvbSBcIi4uL3NlcnZpY2VzL3RvZ2dsZUdyb3VwLnNlcnZpY2VcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy10b2dnbGVcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy10b2dnbGUuY29tcG9uZW50Lmh0bWxcIixcclxuICBwcm92aWRlcnM6IFtdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVG9nZ2xlQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHZhbHVlO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DbGljazogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3Muc2VsZWN0ZWRcIikgZ2V0IHZhbGlkKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuc2VsZWN0ZWQ7XHJcbiAgfVxyXG5cclxuICBAQ29udGVudENoaWxkcmVuKER4Y1RvZ2dsZUljb25Db21wb25lbnQpXHJcbiAgZHhjVG9nZ2xlSWNvbjogUXVlcnlMaXN0PER4Y1RvZ2dsZUljb25Db21wb25lbnQ+O1xyXG5cclxuICBzZWxlY3RlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHRhYkluZGV4VmFsdWU6IG51bWJlciA9IDA7XHJcblxyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSBzZXJ2aWNlOiBUb2dnbGVHcm91cFNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNkUmVmOiBDaGFuZ2VEZXRlY3RvclJlZlxyXG4gICkge1xyXG4gICAgdGhpcy5zZXJ2aWNlLnRhYkluZGV4VmFsdWUuc3Vic2NyaWJlKCh2YWx1ZSkgPT4ge1xyXG4gICAgICBpZiAodmFsdWUpIHtcclxuICAgICAgICB0aGlzLnRhYkluZGV4VmFsdWUgPSB2YWx1ZTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICBpZiAodGhpcy5keGNUb2dnbGVJY29uLmxlbmd0aCAhPT0gMCkge1xyXG4gICAgICB0aGlzLmxhYmVsID0gbnVsbDtcclxuICAgICAgdGhpcy5jZFJlZi5kZXRlY3RDaGFuZ2VzKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHt9XHJcblxyXG4gIG9uQ2xpY2tIYW5kbGVyKCkge1xyXG4gICAgdGhpcy5zZXJ2aWNlLnNldFNlbGVjdGVkKHRoaXMudmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoKSB7XHJcbiAgICB0aGlzLnNlcnZpY2UudmFsdWVzLnN1YnNjcmliZSgodmFsdWVzKSA9PiB7XHJcbiAgICAgIGlmICh2YWx1ZXMgJiYgdmFsdWVzLmluY2x1ZGVzKHRoaXMudmFsdWUpICYmIHRoaXMuc2VsZWN0ZWQgPT09IGZhbHNlKSB7XHJcbiAgICAgICAgdGhpcy5zZWxlY3RlZCA9IHRydWU7XHJcbiAgICAgIH0gZWxzZSBpZiAoXHJcbiAgICAgICAgdmFsdWVzICYmXHJcbiAgICAgICAgIXZhbHVlcy5pbmNsdWRlcyh0aGlzLnZhbHVlKSAmJlxyXG4gICAgICAgIHRoaXMuc2VsZWN0ZWQgPT09IHRydWVcclxuICAgICAgKSB7XHJcbiAgICAgICAgdGhpcy5zZWxlY3RlZCA9IGZhbHNlO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICB9XHJcbn1cclxuIl19