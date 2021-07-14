import { coerceNumberProperty } from '@angular/cdk/coercion';
import { Input } from '@angular/core';
import { InputTextService } from '../services/inputText.service';
import { Component, EventEmitter, HostBinding, HostListener, Output, } from "@angular/core";
export class DxcInputSuffixIconComponent {
    constructor(service) {
        this.service = service;
        this.onClickSuffix = new EventEmitter();
        this.hasOnClick = false;
        this.isDisabled = false;
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    suffixClicked() {
        this.onClickSuffix.emit();
    }
    ngOnInit() {
        this.service.isDisabled.subscribe((value) => {
            if (value) {
                this.isDisabled = value;
            }
        });
        if (this.onClickSuffix.observers.length > 0) {
            this.hasOnClick = true;
        }
    }
    ngOnChanges() { }
}
DxcInputSuffixIconComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-input-suffix-icon",
                template: "<div class=\"containerIcon\" [tabindex]=\"hasOnClick && !isDisabled ? tabIndexValue : -1\">\r\n    <ng-content></ng-content>\r\n</div>"
            },] }
];
DxcInputSuffixIconComponent.ctorParameters = () => [
    { type: InputTextService }
];
DxcInputSuffixIconComponent.propDecorators = {
    tabIndexValue: [{ type: Input }],
    onClickSuffix: [{ type: Output }],
    hasOnClick: [{ type: HostBinding, args: ["class.onClickIconElement",] }],
    suffixClicked: [{ type: HostListener, args: ["click",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWlucHV0LXN1ZmZpeC1pY29uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLXRleHQtaW5wdXQvZHhjLWlucHV0LXN1ZmZpeC1pY29uL2R4Yy1pbnB1dC1zdWZmaXgtaWNvbi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLG9CQUFvQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDN0QsT0FBTyxFQUFFLEtBQUssRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN0QyxPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUNqRSxPQUFPLEVBQ0gsU0FBUyxFQUNYLFlBQVksRUFDWixXQUFXLEVBQ1gsWUFBWSxFQUVWLE1BQU0sR0FDUCxNQUFNLGVBQWUsQ0FBQztBQU12QixNQUFNLE9BQU8sMkJBQTJCO0lBNkJ0QyxZQUFvQixPQUF5QjtRQUF6QixZQUFPLEdBQVAsT0FBTyxDQUFrQjtRQXBCNUIsa0JBQWEsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUNuQyxlQUFVLEdBQVksS0FBSyxDQUFDO1FBRXJFLGVBQVUsR0FBWSxLQUFLLENBQUM7SUFpQm9CLENBQUM7SUE1QmpELElBQ0ksYUFBYTtRQUNmLE9BQU8sSUFBSSxDQUFDLGNBQWMsQ0FBQztJQUM3QixDQUFDO0lBQ0QsSUFBSSxhQUFhLENBQUMsS0FBYTtRQUM3QixJQUFJLENBQUMsY0FBYyxHQUFHLG9CQUFvQixDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3BELENBQUM7SUFPc0IsYUFBYTtRQUNsQyxJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksRUFBRSxDQUFDO0lBQzVCLENBQUM7SUFFRCxRQUFRO1FBQ04sSUFBSSxDQUFDLE9BQU8sQ0FBQyxVQUFVLENBQUMsU0FBUyxDQUFDLENBQUMsS0FBSyxFQUFFLEVBQUU7WUFDMUMsSUFBSSxLQUFLLEVBQUU7Z0JBQ1QsSUFBSSxDQUFDLFVBQVUsR0FBRyxLQUFLLENBQUM7YUFDekI7UUFDSCxDQUFDLENBQUMsQ0FBQztRQUNILElBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxTQUFTLENBQUMsTUFBTSxHQUFHLENBQUMsRUFBQztZQUN6QyxJQUFJLENBQUMsVUFBVSxHQUFHLElBQUksQ0FBQztTQUN4QjtJQUNILENBQUM7SUFJTSxXQUFXLEtBQVUsQ0FBQzs7O1lBbkM5QixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLHVCQUF1QjtnQkFDakMsa0pBQXFEO2FBQ3REOzs7WUFiTSxnQkFBZ0I7Ozs0QkFlcEIsS0FBSzs0QkFRTCxNQUFNO3lCQUNOLFdBQVcsU0FBQywwQkFBMEI7NEJBSXRDLFlBQVksU0FBQyxPQUFPIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgY29lcmNlTnVtYmVyUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5pbXBvcnQgeyBJbnB1dCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBJbnB1dFRleHRTZXJ2aWNlIH0gZnJvbSAnLi4vc2VydmljZXMvaW5wdXRUZXh0LnNlcnZpY2UnO1xyXG5pbXBvcnQge1xyXG4gICAgQ29tcG9uZW50LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBIb3N0TGlzdGVuZXIsXHJcbiAgICBPbkNoYW5nZXMsXHJcbiAgICBPdXRwdXQsXHJcbiAgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG4gIFxyXG4gIEBDb21wb25lbnQoe1xyXG4gICAgc2VsZWN0b3I6IFwiZHhjLWlucHV0LXN1ZmZpeC1pY29uXCIsXHJcbiAgICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1pbnB1dC1zdWZmaXgtaWNvbi5jb21wb25lbnQuaHRtbFwiLFxyXG4gIH0pXHJcbiAgZXhwb3J0IGNsYXNzIER4Y0lucHV0U3VmZml4SWNvbkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgICBASW5wdXQoKVxyXG4gICAgZ2V0IHRhYkluZGV4VmFsdWUoKTogbnVtYmVyIHtcclxuICAgICAgcmV0dXJuIHRoaXMuX3RhYkluZGV4VmFsdWU7XHJcbiAgICB9XHJcbiAgICBzZXQgdGFiSW5kZXhWYWx1ZSh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICAgIHRoaXMuX3RhYkluZGV4VmFsdWUgPSBjb2VyY2VOdW1iZXJQcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgICB9XHJcbiAgICBwcml2YXRlIF90YWJJbmRleFZhbHVlO1xyXG4gICAgQE91dHB1dCgpIHB1YmxpYyBvbkNsaWNrU3VmZml4OiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gICAgQEhvc3RCaW5kaW5nKFwiY2xhc3Mub25DbGlja0ljb25FbGVtZW50XCIpIGhhc09uQ2xpY2s6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgICBpc0Rpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgXHJcbiAgICBASG9zdExpc3RlbmVyKFwiY2xpY2tcIikgc3VmZml4Q2xpY2tlZCgpIHtcclxuICAgICAgdGhpcy5vbkNsaWNrU3VmZml4LmVtaXQoKTtcclxuICAgIH1cclxuXHJcbiAgICBuZ09uSW5pdCgpIHtcclxuICAgICAgdGhpcy5zZXJ2aWNlLmlzRGlzYWJsZWQuc3Vic2NyaWJlKCh2YWx1ZSkgPT4ge1xyXG4gICAgICAgIGlmICh2YWx1ZSkge1xyXG4gICAgICAgICAgdGhpcy5pc0Rpc2FibGVkID0gdmFsdWU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgICAgaWYodGhpcy5vbkNsaWNrU3VmZml4Lm9ic2VydmVycy5sZW5ndGggPiAwKXtcclxuICAgICAgICB0aGlzLmhhc09uQ2xpY2sgPSB0cnVlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgXHJcbiAgICBjb25zdHJ1Y3Rvcihwcml2YXRlIHNlcnZpY2U6IElucHV0VGV4dFNlcnZpY2UpIHt9XHJcbiAgXHJcbiAgICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7fVxyXG4gIH1cclxuICAiXX0=