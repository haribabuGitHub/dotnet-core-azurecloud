import { ConfigurationsetupService } from './../services/startup/configurationsetup.service';
import { List } from 'immutable';
import { Component, Input, Output, EventEmitter } from '@angular/core';
export class DxcToolbarComponent {
    constructor(configService) {
        this.configService = configService;
        this.allowSearch = true;
        this.toolTipPos = 'below';
        this.onclick = (event) => {
            this.onClick.emit(event);
        };
        this.onClick = new EventEmitter();
        this.searchClick = new EventEmitter();
    }
    ngOnInit() {
    }
    onInput(event) {
        this.searchClick.emit(event.target.value);
    }
}
DxcToolbarComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-toolbar',
                template: "<div class=\"toolbarcontainer p-1\">\r\n  <dxc-button *ngIf=\"allowSearch\" size=\"small\" id=\"search-1\" matTooltip=\"Search\" class=\"search-button\" mode=\"secondary\" >\r\n    <dxc-button-icon>\r\n        <mat-icon class=\"mat-icon material-icons\" attr.aria-label=\"Search\">search</mat-icon>\r\n        <input type=\"search\" class=\"search-input-box\" autocomplete=\"off\" placeholder=\"Search\" (input)=\"onInput($event)\">\r\n    </dxc-button-icon>\r\n  </dxc-button>\r\n  <ng-container *ngFor=\"let btn of toolBarList; index as i; first as isFirst; last as isLast;\">\r\n    <dxc-button size=\"small\" mode=\"secondary\" (onClick)=\"onclick(btn)\" *ngIf=\"configService.configservice.ButtonIcon[btn.rel.toLowerCase()] !== undefined &&\r\n    configService.configservice.ButtonIcon[btn.rel] !=='' && !btn.hidden\" [matTooltip]=\"configService.configservice.Resource[btn.rel.toLowerCase()]\">\r\n      <dxc-button-icon>\r\n        <mat-icon aria-hidden=\"false\" [attr.aria-label]=\"configService.configservice.Resource[btn.rel.toLowerCase()]\">\r\n          {{configService.configservice.ButtonIcon[btn.rel]}}</mat-icon>\r\n      </dxc-button-icon>\r\n    </dxc-button>\r\n  </ng-container>\r\n</div>\r\n",
                styles: [".toolbarcontainer{display:flex;float:right;padding:.2em}.search-button{width:100%}.search-input-box{box-shadow:none!important;color:var(--mat-input-element-color)!important;margin:0;outline:none!important;padding:0;position:relative;right:0}@media only screen and (max-width:600px){#search-1:focus-within input[type=search]:focus{width:200px}}"]
            },] }
];
DxcToolbarComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
DxcToolbarComponent.propDecorators = {
    toolBarList: [{ type: Input }],
    allowSearch: [{ type: Input }],
    toolTipPos: [{ type: Input }],
    onClick: [{ type: Output }],
    searchClick: [{ type: Output }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRvb2xiYXIuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtdG9vbGJhci9keGMtdG9vbGJhci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sa0RBQWtELENBQUM7QUFDN0YsT0FBTyxFQUFFLElBQUksRUFBRSxNQUFNLFdBQVcsQ0FBQztBQUNqQyxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBUy9FLE1BQU0sT0FBTyxtQkFBbUI7SUFTOUIsWUFBbUIsYUFBd0M7UUFBeEMsa0JBQWEsR0FBYixhQUFhLENBQTJCO1FBUGxELGdCQUFXLEdBQUcsSUFBSSxDQUFDO1FBQ25CLGVBQVUsR0FBVyxPQUFPLENBQUM7UUFjdEMsWUFBTyxHQUFHLENBQUMsS0FBYSxFQUFFLEVBQUU7WUFDMUIsSUFBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDM0IsQ0FBQyxDQUFBO1FBVEMsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBQzFDLElBQUksQ0FBQyxXQUFXLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztJQUNoRCxDQUFDO0lBRUQsUUFBUTtJQUNSLENBQUM7SUFNTSxPQUFPLENBQUMsS0FBVTtRQUN2QixJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQzVDLENBQUM7OztZQTVCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGFBQWE7Z0JBQ3ZCLDBzQ0FBMkM7O2FBRTVDOzs7WUFWUSx5QkFBeUI7OzswQkFZL0IsS0FBSzswQkFDTCxLQUFLO3lCQUNMLEtBQUs7c0JBQ0wsTUFBTTswQkFDTixNQUFNIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEJ1dHRvbiB9IGZyb20gJy4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcblxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtdG9vbGJhcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy10b29sYmFyLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtdG9vbGJhci5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUb29sYmFyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSB0b29sQmFyTGlzdDogTGlzdDxCdXR0b24+O1xyXG4gIEBJbnB1dCgpIGFsbG93U2VhcmNoID0gdHJ1ZTtcclxuICBASW5wdXQoKSB0b29sVGlwUG9zOiBzdHJpbmcgPSAnYmVsb3cnO1xyXG4gIEBPdXRwdXQoKSBvbkNsaWNrOiBFdmVudEVtaXR0ZXI8QnV0dG9uPjtcclxuICBAT3V0cHV0KCkgc2VhcmNoQ2xpY2s6IEV2ZW50RW1pdHRlcjxzdHJpbmc+O1xyXG5cclxuICBidXR0b25NYXBwaW5nOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIHJlc291cmNlczogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBjb25zdHJ1Y3RvcihwdWJsaWMgY29uZmlnU2VydmljZTogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkge1xyXG4gICAgdGhpcy5vbkNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxCdXR0b24+KCk7XHJcbiAgICB0aGlzLnNlYXJjaENsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIG9uY2xpY2sgPSAoZXZlbnQ6IEJ1dHRvbikgPT4ge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uSW5wdXQoZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5zZWFyY2hDbGljay5lbWl0KGV2ZW50LnRhcmdldC52YWx1ZSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==