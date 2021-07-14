import { Component } from '@angular/core';
export class SimplecellclickComponent {
    constructor() { }
    agInit(params) {
        this.params = params;
        this.cellValue = params.value;
        this.params.context.componentParent.gridEventCall(this.params.colDef, this.params.data, 'click');
    }
    getValue() {
        return this.cellValue;
    }
    getGui() {
        return document.createElement('div');
    }
    destroy() {
    }
}
SimplecellclickComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-simplecellclick',
                template: "\r\n",
                styles: [""]
            },] }
];
SimplecellclickComponent.ctorParameters = () => [];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2ltcGxlY2VsbGNsaWNrLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWdyaWQvc2ltcGxlY2VsbGNsaWNrcmVuZGVyZXIvc2ltcGxlY2VsbGNsaWNrLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLE1BQU0sZUFBZSxDQUFDO0FBT2xELE1BQU0sT0FBTyx3QkFBd0I7SUFFbkMsZ0JBQWdCLENBQUM7SUFLakIsTUFBTSxDQUFDLE1BQVc7UUFDZCxJQUFJLENBQUMsTUFBTSxHQUFHLE1BQU0sQ0FBQztRQUNyQixJQUFJLENBQUMsU0FBUyxHQUFHLE1BQU0sQ0FBQyxLQUFLLENBQUM7UUFDOUIsSUFBSSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsZUFBZSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLE1BQU0sRUFBRSxJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksRUFBRSxPQUFPLENBQUMsQ0FBQztJQUNyRyxDQUFDO0lBRUQsUUFBUTtRQUNOLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQztJQUN4QixDQUFDO0lBRUQsTUFBTTtRQUNKLE9BQVEsUUFBUSxDQUFDLGFBQWEsQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUN4QyxDQUFDO0lBRUQsT0FBTztJQUNQLENBQUM7OztZQTNCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLHFCQUFxQjtnQkFDL0IsZ0JBQStDOzthQUVoRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IElDZWxsRWRpdG9yQ29tcCB9IGZyb20gJ2FnLWdyaWQtY29tbXVuaXR5JztcclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtc2ltcGxlY2VsbGNsaWNrJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vc2ltcGxlY2VsbGNsaWNrLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9zaW1wbGVjZWxsY2xpY2suY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2ltcGxlY2VsbGNsaWNrQ29tcG9uZW50IGltcGxlbWVudHMgSUNlbGxFZGl0b3JDb21wIHtcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuIFxyXG4gIHB1YmxpYyBwYXJhbXM6IGFueTtcclxuICBwcml2YXRlIGNlbGxWYWx1ZTogYW55O1xyXG5cclxuICBhZ0luaXQocGFyYW1zOiBhbnkpOiB2b2lkIHtcclxuICAgICAgdGhpcy5wYXJhbXMgPSBwYXJhbXM7XHJcbiAgICAgIHRoaXMuY2VsbFZhbHVlID0gcGFyYW1zLnZhbHVlO1xyXG4gICAgICB0aGlzLnBhcmFtcy5jb250ZXh0LmNvbXBvbmVudFBhcmVudC5ncmlkRXZlbnRDYWxsKHRoaXMucGFyYW1zLmNvbERlZiwgdGhpcy5wYXJhbXMuZGF0YSwgJ2NsaWNrJyk7XHJcbiAgfVxyXG5cclxuICBnZXRWYWx1ZSgpIHtcclxuICAgIHJldHVybiB0aGlzLmNlbGxWYWx1ZTtcclxuICB9XHJcblxyXG4gIGdldEd1aSgpOiBIVE1MRWxlbWVudCB7XHJcbiAgICByZXR1cm4gIGRvY3VtZW50LmNyZWF0ZUVsZW1lbnQoJ2RpdicpO1xyXG4gIH1cclxuXHJcbiAgZGVzdHJveT8oKTogdm9pZCB7XHJcbiAgfVxyXG5cclxuXHJcbn1cclxuIl19