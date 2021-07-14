;
import { Directive, Input, EventEmitter, Output, ElementRef } from '@angular/core';
export class ScrollSpyDirective {
    constructor(_el) {
        this._el = _el;
        this.spiedTags = [];
        this.offset = 0;
        this.sectionChange = new EventEmitter();
    }
    ;
    track(event) {
        let currentSection;
        const children = this._el.nativeElement.children;
        const scrollTop = event.target.scrollingElement.scrollTop;
        const parentOffset = event.target.scrollingElement.offsetTop + this.offset;
        for (let i = 0; i < children.length; i++) {
            const element = children[i];
            if (this.spiedTags.some(spiedTag => spiedTag === element.tagName)) {
                if ((element.offsetTop - parentOffset - 5) <= scrollTop) {
                    currentSection = element.id;
                }
            }
        }
        if (currentSection !== this.currentSection && currentSection !== undefined) {
            this.currentSection = currentSection.substr(currentSection.length - 1);
            this.sectionChange.emit(this.currentSection);
        }
    }
}
ScrollSpyDirective.decorators = [
    { type: Directive, args: [{
                selector: '[scroll-spy]',
                host: { '(window:scroll)': 'track($event)' }
            },] }
];
ScrollSpyDirective.ctorParameters = () => [
    { type: ElementRef }
];
ScrollSpyDirective.propDecorators = {
    spiedTags: [{ type: Input }],
    offset: [{ type: Input }],
    sectionChange: [{ type: Output }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2Nyb2xsLXNweS5kaXJlY3RpdmUuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL3Njcm9sbC1zcHkvc2Nyb2xsLXNweS5kaXJlY3RpdmUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsQ0FBQztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLFlBQVksRUFBRSxNQUFNLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBT3BGLE1BQU0sT0FBTyxrQkFBa0I7SUFTN0IsWUFBb0IsR0FBZTtRQUFmLFFBQUcsR0FBSCxHQUFHLENBQVk7UUFQbkIsY0FBUyxHQUFHLEVBQUUsQ0FBQztRQUNmLFdBQU0sR0FBWSxDQUFDLENBQUM7UUFFbkIsa0JBQWEsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO0lBSXRCLENBQUM7SUFOSCxDQUFDO0lBUXJDLEtBQUssQ0FBQyxLQUFVO1FBRWQsSUFBSSxjQUFzQixDQUFDO1FBRTNCLE1BQU0sUUFBUSxHQUFHLElBQUksQ0FBQyxHQUFHLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQztRQUNqRCxNQUFNLFNBQVMsR0FBRyxLQUFLLENBQUMsTUFBTSxDQUFDLGdCQUFnQixDQUFDLFNBQVMsQ0FBQztRQUMxRCxNQUFNLFlBQVksR0FBRyxLQUFLLENBQUMsTUFBTSxDQUFDLGdCQUFnQixDQUFDLFNBQVMsR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDO1FBRTNFLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxRQUFRLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFO1lBQ3RDLE1BQU0sT0FBTyxHQUFHLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQztZQUM1QixJQUFJLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLFFBQVEsQ0FBQyxFQUFFLENBQUMsUUFBUSxLQUFLLE9BQU8sQ0FBQyxPQUFPLENBQUMsRUFBRTtnQkFDakUsSUFBSSxDQUFDLE9BQU8sQ0FBQyxTQUFTLEdBQUcsWUFBWSxHQUFHLENBQUMsQ0FBQyxJQUFJLFNBQVMsRUFBRTtvQkFDdkQsY0FBYyxHQUFJLE9BQU8sQ0FBQyxFQUFFLENBQUM7aUJBQzlCO2FBQ0Y7U0FDSDtRQUVGLElBQUksY0FBYyxLQUFLLElBQUksQ0FBQyxjQUFjLElBQUksY0FBYyxLQUFLLFNBQVMsRUFBRTtZQUMxRSxJQUFJLENBQUMsY0FBYyxHQUFHLGNBQWMsQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLE1BQU0sR0FBRyxDQUFDLENBQUMsQ0FBQztZQUN2RSxJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsY0FBYyxDQUFDLENBQUM7U0FDOUM7SUFDSCxDQUFDOzs7WUFyQ0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxjQUFjO2dCQUN4QixJQUFJLEVBQUUsRUFBQyxpQkFBaUIsRUFBRSxlQUFlLEVBQUM7YUFFM0M7OztZQU5pRCxVQUFVOzs7d0JBU3pELEtBQUs7cUJBQ0wsS0FBSzs0QkFFTCxNQUFNIiwic291cmNlc0NvbnRlbnQiOlsiO2ltcG9ydCB7IERpcmVjdGl2ZSwgSW5wdXQsIEV2ZW50RW1pdHRlciwgT3V0cHV0LCBFbGVtZW50UmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5ARGlyZWN0aXZlKHtcclxuICBzZWxlY3RvcjogJ1tzY3JvbGwtc3B5XScsXHJcbiAgaG9zdDogeycod2luZG93OnNjcm9sbCknOiAndHJhY2soJGV2ZW50KSd9XHJcblxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2Nyb2xsU3B5RGlyZWN0aXZlIHtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIHNwaWVkVGFncyA9IFtdO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBvZmZzZXQgOiBudW1iZXIgPSAwOztcclxuIFxyXG4gIEBPdXRwdXQoKSBwdWJsaWMgc2VjdGlvbkNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG5cclxuICBwcml2YXRlIGN1cnJlbnRTZWN0aW9uOiBzdHJpbmc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgX2VsOiBFbGVtZW50UmVmKSB7fVxyXG5cclxuICB0cmFjayhldmVudDogYW55KSB7XHJcbiAgICBcclxuICAgIGxldCBjdXJyZW50U2VjdGlvbjogc3RyaW5nO1xyXG5cclxuICAgIGNvbnN0IGNoaWxkcmVuID0gdGhpcy5fZWwubmF0aXZlRWxlbWVudC5jaGlsZHJlbjtcclxuICAgIGNvbnN0IHNjcm9sbFRvcCA9IGV2ZW50LnRhcmdldC5zY3JvbGxpbmdFbGVtZW50LnNjcm9sbFRvcDtcclxuICAgIGNvbnN0IHBhcmVudE9mZnNldCA9IGV2ZW50LnRhcmdldC5zY3JvbGxpbmdFbGVtZW50Lm9mZnNldFRvcCArIHRoaXMub2Zmc2V0O1xyXG5cclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgY2hpbGRyZW4ubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjb25zdCBlbGVtZW50ID0gY2hpbGRyZW5baV07ICAgICAgXHJcbiAgICAgICAgaWYgKHRoaXMuc3BpZWRUYWdzLnNvbWUoc3BpZWRUYWcgPT4gc3BpZWRUYWcgPT09IGVsZW1lbnQudGFnTmFtZSkpIHtcclxuICAgICAgICAgIGlmICgoZWxlbWVudC5vZmZzZXRUb3AgLSBwYXJlbnRPZmZzZXQgLSA1KSA8PSBzY3JvbGxUb3ApIHtcclxuICAgICAgICAgICAgY3VycmVudFNlY3Rpb24gPSAgZWxlbWVudC5pZDtcclxuICAgICAgICAgIH0gXHJcbiAgICAgICAgfVxyXG4gICAgIH1cclxuXHJcbiAgICBpZiAoY3VycmVudFNlY3Rpb24gIT09IHRoaXMuY3VycmVudFNlY3Rpb24gJiYgY3VycmVudFNlY3Rpb24gIT09IHVuZGVmaW5lZCkge1xyXG4gICAgICB0aGlzLmN1cnJlbnRTZWN0aW9uID0gY3VycmVudFNlY3Rpb24uc3Vic3RyKGN1cnJlbnRTZWN0aW9uLmxlbmd0aCAtIDEpO1xyXG4gICAgICB0aGlzLnNlY3Rpb25DaGFuZ2UuZW1pdCh0aGlzLmN1cnJlbnRTZWN0aW9uKTtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19