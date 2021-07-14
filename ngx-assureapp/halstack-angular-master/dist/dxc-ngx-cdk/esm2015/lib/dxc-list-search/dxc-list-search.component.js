import { Component, Input, Output, EventEmitter } from '@angular/core';
export class DxcListSearchComponent {
    constructor() {
        this.value = '';
        this.valueChange = new EventEmitter();
        this.onSearchChange = new EventEmitter();
        this.onChange = (event) => {
            this.onSearchChange.emit(this.value);
            this.valueChange.emit(this.value);
        };
    }
    ngOnInit() {
    }
}
DxcListSearchComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-list-search',
                template: "<div class=\"home-content\">\r\n  <dxc-input-text class=\"dropDownMenuInput\" [(value)]=\"value\" (onChange)=\"onChange($event)\"></dxc-input-text>\r\n</div>\r\n",
                styles: ["dxc-textinput::ng-deep .mat-form-field-underline{width:0!important}dxc-textinput::ng-deep .mat-input-element{height:16px!important}.home-content .dropDownMenuListItemFocus{background:#f6f6f6;padding:7.5px 15px}.home-content .dropDownMenuListItem{padding:7.5px 15px}.home-content .dropDownMenuListItemTitle{color:#333;font-size:14px}.home-content .dropDownMenuListItemContent{color:#666;font-size:12px}.home-content .dropDownMenuInput{border:1px solid #ccc;border-radius:5px;font-size:13px;outline:0;padding:7px 10px;transition:all .25s ease;width:100%}.home-content .dropDownMenuInput::-webkit-input-placeholder{color:#ccc}.home-content .dropDownMenuInput:-ms-input-placeholder{color:#ccc}.home-content .dropDownMenuInput:-moz-placeholder,.home-content .dropDownMenuInput::-moz-placeholder{color:#ccc;opacity:1}.home-content .dropDownMenuInput:focus{border:1px solid #38d;box-shadow:0 0 8px rgba(51,136,221,.5)}"]
            },] }
];
DxcListSearchComponent.ctorParameters = () => [];
DxcListSearchComponent.propDecorators = {
    value: [{ type: Input }],
    valueChange: [{ type: Output }],
    onSearchChange: [{ type: Output }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxpc3Qtc2VhcmNoLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWxpc3Qtc2VhcmNoL2R4Yy1saXN0LXNlYXJjaC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQVUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQU8vRSxNQUFNLE9BQU8sc0JBQXNCO0lBTWpDO1FBTFMsVUFBSyxHQUFHLEVBQUUsQ0FBQztRQUNWLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQUV6QyxtQkFBYyxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7UUFPdEQsYUFBUSxHQUFHLENBQUMsS0FBSyxFQUFFLEVBQUU7WUFDbkIsSUFBSSxDQUFDLGNBQWMsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1lBQ3JDLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUNwQyxDQUFDLENBQUE7SUFSZSxDQUFDO0lBRWpCLFFBQVE7SUFDUixDQUFDOzs7WUFkRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGlCQUFpQjtnQkFDM0IsNktBQStDOzthQUVoRDs7OztvQkFFRSxLQUFLOzBCQUNMLE1BQU07NkJBRU4sTUFBTSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgSW5wdXQsIE9uSW5pdCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWxpc3Qtc2VhcmNoJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZHhjLWxpc3Qtc2VhcmNoLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtbGlzdC1zZWFyY2guY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjTGlzdFNlYXJjaENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgdmFsdWUgPSAnJztcclxuICBAT3V0cHV0KCkgdmFsdWVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuXHJcbiAgQE91dHB1dCgpIG9uU2VhcmNoQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgb25DaGFuZ2UgPSAoZXZlbnQpID0+IHtcclxuICAgIHRoaXMub25TZWFyY2hDaGFuZ2UuZW1pdCh0aGlzLnZhbHVlKTtcclxuICAgIHRoaXMudmFsdWVDaGFuZ2UuZW1pdCh0aGlzLnZhbHVlKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==