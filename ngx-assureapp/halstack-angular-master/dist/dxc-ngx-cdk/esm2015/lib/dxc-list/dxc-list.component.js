import { ScrollService } from './../services/scroll.service';
import { Component, Input, Output, EventEmitter } from '@angular/core';
export class DxcListComponent {
    constructor(scrollService) {
        this.scrollService = scrollService;
        this.sortOrder = 'asc';
        this.sortField = 'title';
        this.hrefContent = '';
        this.infoToolTipPos = 'below';
        this.modeState = {};
        this.currentselectionChange = new EventEmitter();
        this.selectEvent = new EventEmitter();
        this.selected = (item) => {
            this.currentselection = item;
            this.currentselectionChange.emit(item);
            this.selectEvent.emit(item);
            if (item.name) {
                this.scrollToId(item.name);
            }
        };
    }
    ngOnInit() {
    }
    ngOnChanges(changes) {
    }
    scrollToId(id) {
        this.scrollService.scrollToElementById('scroll_' + id);
    }
    scrollToElement(element) {
        this.scrollService.scrollToElement(element);
    }
}
DxcListComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-list',
                template: "<div class=\"card-body list-card h-100 p-1\">\r\n  <ul class=\"list-unstyled mb-0\" role=\"tablist\">\r\n    <ng-container *ngFor=\"let item of list  | sortBy: sortOrder: sortField\">\r\n      <li id=\"{{item?.name || item?.id}}\" role=\"tab\" [attr.aria-label]=\"item?.title || item?.label\" class=\"leftMenuItem\"\r\n        [class.highlightsection]=\"currentselection?.name === item?.name\" (click)=\"selected(item)\">\r\n        <mat-icon *ngIf=\"item?.iconname != null && item?.iconName != ''\" class=\"material-icons left-material-icons-fdm\">\r\n          {{item?.iconname || item?.iconName}}</mat-icon>\r\n        <a href=\"javascript:void(0);\" target=\"_self\" class=\"btn-link-list\" matTooltip=\"{{item?.title || item?.label}}\" [matTooltipPosition]=\"infoToolTipPos\"\r\n          [class.highlightext]=\"currentselection?.name === item?.name\">{{item?.title || item?.label}}</a>\r\n      </li>\r\n    </ng-container>\r\n  </ul>\r\n</div>\r\n",
                styles: [".leftMenuItem{border:1px solid #f3f3f3;cursor:pointer;margin-bottom:0;padding:5px 0 5px 5px;position:relative}.highlightsection{border-left:3px solid #499fea;font-size:13px;margin-bottom:10px;padding:4px 6px}.highlightext{color:#499fea}.list-card{height:84vh;padding:.2em}"]
            },] }
];
DxcListComponent.ctorParameters = () => [
    { type: ScrollService }
];
DxcListComponent.propDecorators = {
    list: [{ type: Input }],
    sortOrder: [{ type: Input, args: ['sortorder',] }],
    sortField: [{ type: Input, args: ['sortfield',] }],
    hrefContent: [{ type: Input, args: ['hrefcontent',] }],
    infoToolTipPos: [{ type: Input, args: ['infotooltippos',] }],
    modeState: [{ type: Input }],
    currentselectionChange: [{ type: Output }],
    selectEvent: [{ type: Output }],
    currentselection: [{ type: Input }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxpc3QuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtbGlzdC9keGMtbGlzdC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBQzdELE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQTRCLE1BQU0sZUFBZSxDQUFDO0FBT3pHLE1BQU0sT0FBTyxnQkFBZ0I7SUFVM0IsWUFBb0IsYUFBNEI7UUFBNUIsa0JBQWEsR0FBYixhQUFhLENBQWU7UUFSNUIsY0FBUyxHQUFHLEtBQUssQ0FBQztRQUNsQixjQUFTLEdBQUcsT0FBTyxDQUFDO1FBQ2xCLGdCQUFXLEdBQUcsRUFBRSxDQUFDO1FBQ2QsbUJBQWMsR0FBRyxPQUFPLENBQUM7UUFDekMsY0FBUyxHQUFHLEVBQUUsQ0FBQztRQUNkLDJCQUFzQixHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDakQsZ0JBQVcsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQVNuRSxhQUFRLEdBQUcsQ0FBQyxJQUFJLEVBQUUsRUFBRTtZQUNsQixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsSUFBSSxDQUFDO1lBQzdCLElBQUksQ0FBQyxzQkFBc0IsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7WUFDdkMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7WUFDNUIsSUFBSSxJQUFJLENBQUMsSUFBSSxFQUFFO2dCQUNiLElBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxDQUFDO2FBQzVCO1FBQ0gsQ0FBQyxDQUFBO0lBZG1ELENBQUM7SUFFckQsUUFBUTtJQUNSLENBQUM7SUFFRCxXQUFXLENBQUMsT0FBc0I7SUFDbEMsQ0FBQztJQVNELFVBQVUsQ0FBQyxFQUFVO1FBQ25CLElBQUksQ0FBQyxhQUFhLENBQUMsbUJBQW1CLENBQUMsU0FBUyxHQUFDLEVBQUUsQ0FBQyxDQUFDO0lBQ3ZELENBQUM7SUFFRCxlQUFlLENBQUMsT0FBb0I7UUFDbEMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxlQUFlLENBQUMsT0FBTyxDQUFDLENBQUM7SUFDOUMsQ0FBQzs7O1lBcENGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsVUFBVTtnQkFDcEIsczhCQUF3Qzs7YUFFekM7OztZQVBRLGFBQWE7OzttQkFTbkIsS0FBSzt3QkFDTCxLQUFLLFNBQUMsV0FBVzt3QkFDakIsS0FBSyxTQUFDLFdBQVc7MEJBQ2pCLEtBQUssU0FBQyxhQUFhOzZCQUNuQixLQUFLLFNBQUMsZ0JBQWdCO3dCQUN0QixLQUFLO3FDQUNMLE1BQU07MEJBQ04sTUFBTTsrQkFDTixLQUFLIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgU2Nyb2xsU2VydmljZSB9IGZyb20gJy4vLi4vc2VydmljZXMvc2Nyb2xsLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBPbkNoYW5nZXMsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWxpc3QnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtbGlzdC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZHhjLWxpc3QuY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjTGlzdENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgbGlzdDogYW55O1xyXG4gIEBJbnB1dCgnc29ydG9yZGVyJykgc29ydE9yZGVyID0gJ2FzYyc7XHJcbiAgQElucHV0KCdzb3J0ZmllbGQnKSBzb3J0RmllbGQgPSAndGl0bGUnO1xyXG4gIEBJbnB1dCgnaHJlZmNvbnRlbnQnKSBocmVmQ29udGVudCA9ICcnO1xyXG4gIEBJbnB1dCgnaW5mb3Rvb2x0aXBwb3MnKSBpbmZvVG9vbFRpcFBvcyA9ICdiZWxvdyc7XHJcbiAgQElucHV0KCkgbW9kZVN0YXRlID0ge307XHJcbiAgQE91dHB1dCgpIGN1cnJlbnRzZWxlY3Rpb25DaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgc2VsZWN0RXZlbnQ6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQElucHV0KCkgY3VycmVudHNlbGVjdGlvbjogYW55O1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgc2Nyb2xsU2VydmljZTogU2Nyb2xsU2VydmljZSkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcykge1xyXG4gIH1cclxuICBzZWxlY3RlZCA9IChpdGVtKSA9PiB7XHJcbiAgICB0aGlzLmN1cnJlbnRzZWxlY3Rpb24gPSBpdGVtO1xyXG4gICAgdGhpcy5jdXJyZW50c2VsZWN0aW9uQ2hhbmdlLmVtaXQoaXRlbSk7XHJcbiAgICB0aGlzLnNlbGVjdEV2ZW50LmVtaXQoaXRlbSk7XHJcbiAgICBpZiAoaXRlbS5uYW1lKSB7XHJcbiAgICAgIHRoaXMuc2Nyb2xsVG9JZChpdGVtLm5hbWUpO1xyXG4gICAgfVxyXG4gIH1cclxuICBzY3JvbGxUb0lkKGlkOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuc2Nyb2xsU2VydmljZS5zY3JvbGxUb0VsZW1lbnRCeUlkKCdzY3JvbGxfJytpZCk7XHJcbiAgfVxyXG5cclxuICBzY3JvbGxUb0VsZW1lbnQoZWxlbWVudDogSFRNTEVsZW1lbnQpIHtcclxuICAgIHRoaXMuc2Nyb2xsU2VydmljZS5zY3JvbGxUb0VsZW1lbnQoZWxlbWVudCk7XHJcbiAgfVxyXG59XHJcbiJdfQ==