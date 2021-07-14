import { Component, ViewChild, Input, } from "@angular/core";
import { EventEmitter } from "events";
import { css } from "emotion";
import { DxcTabsComponent } from "../dxc-tabs/dxc-tabs.component";
import { BehaviorSubject } from "rxjs";
import { coerceArray, coerceNumberProperty, } from "@angular/cdk/coercion";
export class DxcTabbedSectionComponent {
    constructor() {
        this.tabChange = new EventEmitter();
        this.selectecTab = 0;
        this.TABS_HEIGHT = 54;
        this.offset = 0;
        this.defaultInputs = new BehaviorSubject({
            stickAtPx: 0,
        });
        this.stickAtPx = 0;
    }
    //input attributes
    get stickAtPx() {
        return this._stickAtPx;
    }
    set stickAtPx(value) {
        this._stickAtPx = coerceNumberProperty(value);
    }
    get sections() {
        return this._sections;
    }
    set sections(value) {
        this._sections = coerceArray(value);
    }
    ngOnInit() {
        this.styledDxcSectionTabbedGroup = `${this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue())}`;
        this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
    }
    ngOnChanges(changes) {
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.styledDxcSectionTabbedGroup = `${this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue())}`;
        this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
    }
    scroll(section) {
        const topOfElement = document.getElementById(section).offsetTop - 1;
        window.scroll({ top: topOfElement - this.offset + 10, behavior: "smooth" });
    }
    onSectionChange(sectionId) {
        if (sectionId !== undefined && sectionId !== null) {
            this.tabId = +sectionId;
        }
        else {
            this.tabId = 0;
        }
    }
    calculateOffset(stickAtPx) {
        this.offset = +stickAtPx + this.TABS_HEIGHT;
    }
    setStyledDxcSectionTabbedGroup(input) {
        return css `
      #dxcTabbedSection .mat-tab-group {
        ${input.stickAtPx
            ? css `
              z-index: 300;
              position: sticky;
              top: ${+input.stickAtPx}px;
            `
            : css `
              z-index: 10;
              position: initial;
              top: unset;
            `};
      }
    `;
    }
}
DxcTabbedSectionComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-tabbed-section",
                template: "<div [class]=\"styledDxcSectionTabbedGroup\">\r\n  <dxc-tabs\r\n    disableRipple\r\n    id=\"dxcTabbedSection\"\r\n    [activeTabIndex]=\"tabId\"\r\n  >\r\n    <dxc-tab\r\n      *ngFor=\"let currentSection of sections; let i = index\"\r\n      [label]=\"currentSection.label\"\r\n      (onTabClick)=\"scroll(currentSection.selector + i)\"\r\n    >\r\n    </dxc-tab>\r\n  </dxc-tabs>\r\n  <div\r\n    id=\"parentTabbedContainer\"\r\n    scroll-spy\r\n    [spiedTags]=\"['DIV']\"\r\n    (sectionChange)=\"onSectionChange($event)\"\r\n    [offset]=\"offset\"\r\n  >\r\n    <ng-content></ng-content>\r\n  </div>\r\n</div>\r\n"
            },] }
];
DxcTabbedSectionComponent.ctorParameters = () => [];
DxcTabbedSectionComponent.propDecorators = {
    stickAtPx: [{ type: Input }],
    sections: [{ type: Input }],
    sectionTabGroup: [{ type: ViewChild, args: [DxcTabsComponent, { static: true },] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYmJlZC1zZWN0aW9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhYmJlZC1zZWN0aW9uL2R4Yy10YWJiZWQtc2VjdGlvbi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxTQUFTLEVBQ1QsS0FBSyxHQUVOLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxRQUFRLENBQUM7QUFDdEMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFDTCxXQUFXLEVBQ1gsb0JBQW9CLEdBQ3JCLE1BQU0sdUJBQXVCLENBQUM7QUFNL0IsTUFBTSxPQUFPLHlCQUF5QjtJQW9DcEM7UUFiQSxjQUFTLEdBQUcsSUFBSSxZQUFZLEVBQUUsQ0FBQztRQUMvQixnQkFBVyxHQUFHLENBQUMsQ0FBQztRQUtSLGdCQUFXLEdBQVcsRUFBRSxDQUFDO1FBQ2pDLFdBQU0sR0FBVyxDQUFDLENBQUM7UUFFbkIsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxTQUFTLEVBQUUsQ0FBQztTQUNiLENBQUMsQ0FBQztRQUdELElBQUksQ0FBQyxTQUFTLEdBQUcsQ0FBQyxDQUFDO0lBQ3JCLENBQUM7SUFyQ0Qsa0JBQWtCO0lBQ2xCLElBQ0ksU0FBUztRQUNYLE9BQU8sSUFBSSxDQUFDLFVBQVUsQ0FBQztJQUN6QixDQUFDO0lBQ0QsSUFBSSxTQUFTLENBQUMsS0FBYTtRQUN6QixJQUFJLENBQUMsVUFBVSxHQUFHLG9CQUFvQixDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ2hELENBQUM7SUFHRCxJQUNJLFFBQVE7UUFDVixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUM7SUFDeEIsQ0FBQztJQUNELElBQUksUUFBUSxDQUFDLEtBQWlCO1FBQzVCLElBQUksQ0FBQyxTQUFTLEdBQUcsV0FBVyxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3RDLENBQUM7SUF1QkQsUUFBUTtRQUNOLElBQUksQ0FBQywyQkFBMkIsR0FBRyxHQUFHLElBQUksQ0FBQyw4QkFBOEIsQ0FDdkUsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FDOUIsRUFBRSxDQUFDO1FBQ0osSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLFNBQVMsQ0FBQyxDQUFDO0lBQ2hFLENBQUM7SUFFTSxXQUFXLENBQUMsT0FBc0I7UUFDdkMsTUFBTSxNQUFNLEdBQUcsTUFBTSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQyxNQUFNLENBQUMsQ0FBQyxNQUFNLEVBQUUsSUFBSSxFQUFFLEVBQUU7WUFDMUQsTUFBTSxDQUFDLElBQUksQ0FBQyxHQUFHLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQyxZQUFZLENBQUM7WUFDMUMsT0FBTyxNQUFNLENBQUM7UUFDaEIsQ0FBQyxFQUFFLEVBQUUsQ0FBQyxDQUFDO1FBQ1AsSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLGlDQUFNLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLEdBQUssTUFBTSxFQUFHLENBQUM7UUFDekUsSUFBSSxDQUFDLDJCQUEyQixHQUFHLEdBQUcsSUFBSSxDQUFDLDhCQUE4QixDQUN2RSxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUM5QixFQUFFLENBQUM7UUFDSixJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsU0FBUyxDQUFDLENBQUM7SUFDaEUsQ0FBQztJQUVELE1BQU0sQ0FBQyxPQUFPO1FBQ1osTUFBTSxZQUFZLEdBQUcsUUFBUSxDQUFDLGNBQWMsQ0FBQyxPQUFPLENBQUMsQ0FBQyxTQUFTLEdBQUcsQ0FBQyxDQUFDO1FBQ3BFLE1BQU0sQ0FBQyxNQUFNLENBQUMsRUFBRSxHQUFHLEVBQUUsWUFBWSxHQUFHLElBQUksQ0FBQyxNQUFNLEdBQUcsRUFBRSxFQUFFLFFBQVEsRUFBRSxRQUFRLEVBQUUsQ0FBQyxDQUFDO0lBQzlFLENBQUM7SUFFRCxlQUFlLENBQUMsU0FBaUI7UUFDL0IsSUFBSSxTQUFTLEtBQUssU0FBUyxJQUFJLFNBQVMsS0FBSyxJQUFJLEVBQUU7WUFDakQsSUFBSSxDQUFDLEtBQUssR0FBRyxDQUFDLFNBQVMsQ0FBQztTQUN6QjthQUFNO1lBQ0wsSUFBSSxDQUFDLEtBQUssR0FBRyxDQUFDLENBQUM7U0FDaEI7SUFDSCxDQUFDO0lBRUQsZUFBZSxDQUFDLFNBQWlCO1FBQy9CLElBQUksQ0FBQyxNQUFNLEdBQUcsQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLFdBQVcsQ0FBQztJQUM5QyxDQUFDO0lBRUQsOEJBQThCLENBQUMsS0FBVTtRQUN2QyxPQUFPLEdBQUcsQ0FBQTs7VUFFSixLQUFLLENBQUMsU0FBUztZQUNqQixDQUFDLENBQUMsR0FBRyxDQUFBOzs7cUJBR1EsQ0FBQyxLQUFLLENBQUMsU0FBUzthQUN4QjtZQUNMLENBQUMsQ0FBQyxHQUFHLENBQUE7Ozs7YUFJQTs7S0FFUixDQUFDO0lBQ0osQ0FBQzs7O1lBaEdGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsb0JBQW9CO2dCQUM5QiwwbkJBQWtEO2FBQ25EOzs7O3dCQUdFLEtBQUs7dUJBU0wsS0FBSzs4QkFTTCxTQUFTLFNBQUMsZ0JBQWdCLEVBQUUsRUFBRSxNQUFNLEVBQUUsSUFBSSxFQUFFIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25Jbml0LFxyXG4gIFZpZXdDaGlsZCxcclxuICBJbnB1dCxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEV2ZW50RW1pdHRlciB9IGZyb20gXCJldmVudHNcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgRHhjVGFic0NvbXBvbmVudCB9IGZyb20gXCIuLi9keGMtdGFicy9keGMtdGFicy5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHtcclxuICBjb2VyY2VBcnJheSxcclxuICBjb2VyY2VOdW1iZXJQcm9wZXJ0eSxcclxufSBmcm9tIFwiQGFuZ3VsYXIvY2RrL2NvZXJjaW9uXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtdGFiYmVkLXNlY3Rpb25cIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy10YWJiZWQtc2VjdGlvbi5jb21wb25lbnQuaHRtbFwiLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGFiYmVkU2VjdGlvbkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgLy9pbnB1dCBhdHRyaWJ1dGVzXHJcbiAgQElucHV0KClcclxuICBnZXQgc3RpY2tBdFB4KCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fc3RpY2tBdFB4O1xyXG4gIH1cclxuICBzZXQgc3RpY2tBdFB4KHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX3N0aWNrQXRQeCA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfc3RpY2tBdFB4O1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBzZWN0aW9ucygpOiBBcnJheTxhbnk+IHtcclxuICAgIHJldHVybiB0aGlzLl9zZWN0aW9ucztcclxuICB9XHJcbiAgc2V0IHNlY3Rpb25zKHZhbHVlOiBBcnJheTxhbnk+KSB7XHJcbiAgICB0aGlzLl9zZWN0aW9ucyA9IGNvZXJjZUFycmF5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfc2VjdGlvbnM7XHJcblxyXG4gIEBWaWV3Q2hpbGQoRHhjVGFic0NvbXBvbmVudCwgeyBzdGF0aWM6IHRydWUgfSlcclxuICBwdWJsaWMgc2VjdGlvblRhYkdyb3VwOiBEeGNUYWJzQ29tcG9uZW50O1xyXG5cclxuICB0YWJDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyKCk7XHJcbiAgc2VsZWN0ZWNUYWIgPSAwO1xyXG5cclxuICBzdHlsZWREeGNTZWN0aW9uVGFiYmVkR3JvdXA6IHN0cmluZztcclxuICB0YWJJZDogbnVtYmVyO1xyXG5cclxuICBwcml2YXRlIFRBQlNfSEVJR0hUOiBudW1iZXIgPSA1NDtcclxuICBvZmZzZXQ6IG51bWJlciA9IDA7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgc3RpY2tBdFB4OiAwLFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHtcclxuICAgIHRoaXMuc3RpY2tBdFB4ID0gMDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5zdHlsZWREeGNTZWN0aW9uVGFiYmVkR3JvdXAgPSBgJHt0aGlzLnNldFN0eWxlZER4Y1NlY3Rpb25UYWJiZWRHcm91cChcclxuICAgICAgdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKClcclxuICAgICl9YDtcclxuICAgIHRoaXMuY2FsY3VsYXRlT2Zmc2V0KHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLnN0aWNrQXRQeCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLnN0eWxlZER4Y1NlY3Rpb25UYWJiZWRHcm91cCA9IGAke3RoaXMuc2V0U3R5bGVkRHhjU2VjdGlvblRhYmJlZEdyb3VwKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy5jYWxjdWxhdGVPZmZzZXQodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkuc3RpY2tBdFB4KTtcclxuICB9XHJcblxyXG4gIHNjcm9sbChzZWN0aW9uKSB7XHJcbiAgICBjb25zdCB0b3BPZkVsZW1lbnQgPSBkb2N1bWVudC5nZXRFbGVtZW50QnlJZChzZWN0aW9uKS5vZmZzZXRUb3AgLSAxO1xyXG4gICAgd2luZG93LnNjcm9sbCh7IHRvcDogdG9wT2ZFbGVtZW50IC0gdGhpcy5vZmZzZXQgKyAxMCwgYmVoYXZpb3I6IFwic21vb3RoXCIgfSk7XHJcbiAgfVxyXG5cclxuICBvblNlY3Rpb25DaGFuZ2Uoc2VjdGlvbklkOiBzdHJpbmcpIHtcclxuICAgIGlmIChzZWN0aW9uSWQgIT09IHVuZGVmaW5lZCAmJiBzZWN0aW9uSWQgIT09IG51bGwpIHtcclxuICAgICAgdGhpcy50YWJJZCA9ICtzZWN0aW9uSWQ7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnRhYklkID0gMDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZU9mZnNldChzdGlja0F0UHg6IG51bWJlcikge1xyXG4gICAgdGhpcy5vZmZzZXQgPSArc3RpY2tBdFB4ICsgdGhpcy5UQUJTX0hFSUdIVDtcclxuICB9XHJcblxyXG4gIHNldFN0eWxlZER4Y1NlY3Rpb25UYWJiZWRHcm91cChpbnB1dDogYW55KSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAjZHhjVGFiYmVkU2VjdGlvbiAubWF0LXRhYi1ncm91cCB7XHJcbiAgICAgICAgJHtpbnB1dC5zdGlja0F0UHhcclxuICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICB6LWluZGV4OiAzMDA7XHJcbiAgICAgICAgICAgICAgcG9zaXRpb246IHN0aWNreTtcclxuICAgICAgICAgICAgICB0b3A6ICR7K2lucHV0LnN0aWNrQXRQeH1weDtcclxuICAgICAgICAgICAgYFxyXG4gICAgICAgIDogY3NzYFxyXG4gICAgICAgICAgICAgIHotaW5kZXg6IDEwO1xyXG4gICAgICAgICAgICAgIHBvc2l0aW9uOiBpbml0aWFsO1xyXG4gICAgICAgICAgICAgIHRvcDogdW5zZXQ7XHJcbiAgICAgICAgICAgIGB9O1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=