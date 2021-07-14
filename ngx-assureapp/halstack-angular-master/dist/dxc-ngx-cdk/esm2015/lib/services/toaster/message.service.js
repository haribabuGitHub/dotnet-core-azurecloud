import { ConfigurationsetupService } from './../startup/configurationsetup.service';
import { Injectable } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import * as i0 from "@angular/core";
import * as i1 from "ngx-toastr";
import * as i2 from "../startup/configurationsetup.service";
export class MessageService {
    constructor(toastr, config) {
        this.toastr = toastr;
        this.config = config;
        this.toasterTime = 2000;
    }
    Success(message, header) {
        this.toastr.success(message, header, {
            timeOut: parseInt(this.config.configservice.Settings.toasterDisplayTime, 0),
            positionClass: 'toast-bottom-right',
        });
    }
    Error(message, header, source) {
        var toasterDisplayTime = "2000";
        let activeToast = this.toastr.error(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-top-full-width',
        });
        activeToast.onHidden.subscribe((response) => {
            try {
                if (window.document.getElementById(source) != null) {
                    if (window.document.getElementById(source).getElementsByTagName('input')[0] != undefined) {
                        window.document.getElementById(source).getElementsByTagName('input')[0].focus();
                    }
                    else {
                        window.document.getElementById(source).focus();
                    }
                }
            }
            catch (ex) {
                console.log(ex);
            }
        });
    }
    Warning(message, header) {
        this.toastr.warning(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-top-full',
        });
    }
    Info(message, header) {
        this.toastr.info(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-bottom-right',
        });
    }
    Clear(toastId) {
        this.toastr.clear(toastId);
    }
    Custom(message) {
    }
}
MessageService.ɵprov = i0.ɵɵdefineInjectable({ factory: function MessageService_Factory() { return new MessageService(i0.ɵɵinject(i1.ToastrService), i0.ɵɵinject(i2.ConfigurationsetupService)); }, token: MessageService, providedIn: "root" });
MessageService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
MessageService.ctorParameters = () => [
    { type: ToastrService },
    { type: ConfigurationsetupService }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUNwRixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBZSxhQUFhLEVBQUUsTUFBTSxZQUFZLENBQUM7Ozs7QUFLeEQsTUFBTSxPQUFPLGNBQWM7SUFFekIsWUFDVSxNQUFxQixFQUNyQixNQUFpQztRQURqQyxXQUFNLEdBQU4sTUFBTSxDQUFlO1FBQ3JCLFdBQU0sR0FBTixNQUFNLENBQTJCO1FBSDNDLGdCQUFXLEdBQUcsSUFBSSxDQUFDO0lBT25CLENBQUM7SUFFRCxPQUFPLENBQUMsT0FBZSxFQUFFLE1BQWU7UUFDdEMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNuQyxPQUFPLEVBQUUsUUFBUSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQyxrQkFBa0IsRUFBRSxDQUFDLENBQUM7WUFDM0UsYUFBYSxFQUFFLG9CQUFvQjtTQUNwQyxDQUFDLENBQUM7SUFDTCxDQUFDO0lBRUQsS0FBSyxDQUFDLE9BQWUsRUFBRSxNQUFlLEVBQUUsTUFBZTtRQUNyRCxJQUFJLGtCQUFrQixHQUFHLE1BQU0sQ0FBQztRQUVoQyxJQUFJLFdBQVcsR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxPQUFPLEVBQUUsTUFBTSxFQUFFO1lBQ25ELGNBQWMsRUFBRSxJQUFJO1lBQ3BCLGFBQWEsRUFBRSxzQkFBc0I7U0FFdEMsQ0FBQyxDQUFDO1FBQ0gsV0FBVyxDQUFDLFFBQVEsQ0FBQyxTQUFTLENBQUMsQ0FBQyxRQUFRLEVBQUUsRUFBRTtZQUMxQyxJQUFJO2dCQUNGLElBQUksTUFBTSxDQUFDLFFBQVEsQ0FBQyxjQUFjLENBQUMsTUFBTSxDQUFDLElBQUksSUFBSSxFQUFFO29CQUNsRCxJQUFJLE1BQU0sQ0FBQyxRQUFRLENBQUMsY0FBYyxDQUFDLE1BQU0sQ0FBQyxDQUFDLG9CQUFvQixDQUFDLE9BQU8sQ0FBQyxDQUFDLENBQUMsQ0FBQyxJQUFJLFNBQVMsRUFBRTt3QkFDeEYsTUFBTSxDQUFDLFFBQVEsQ0FBQyxjQUFjLENBQUMsTUFBTSxDQUFDLENBQUMsb0JBQW9CLENBQUMsT0FBTyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxFQUFFLENBQUM7cUJBQ2pGO3lCQUNJO3dCQUNILE1BQU0sQ0FBQyxRQUFRLENBQUMsY0FBYyxDQUFDLE1BQU0sQ0FBQyxDQUFDLEtBQUssRUFBRSxDQUFDO3FCQUNoRDtpQkFDRjthQUNGO1lBQUMsT0FBTyxFQUFFLEVBQUU7Z0JBQ1gsT0FBTyxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsQ0FBQzthQUNqQjtRQUVILENBQUMsQ0FBQyxDQUFBO0lBQ0osQ0FBQztJQUVELE9BQU8sQ0FBQyxPQUFlLEVBQUUsTUFBZTtRQUN0QyxJQUFJLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxPQUFPLEVBQUUsTUFBTSxFQUFFO1lBQ25DLGNBQWMsRUFBRSxJQUFJO1lBQ3BCLGFBQWEsRUFBRSxnQkFBZ0I7U0FDaEMsQ0FBQyxDQUFDO0lBQ0wsQ0FBQztJQUVELElBQUksQ0FBQyxPQUFlLEVBQUUsTUFBZTtRQUNuQyxJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxPQUFPLEVBQUUsTUFBTSxFQUFFO1lBQ2hDLGNBQWMsRUFBRSxJQUFJO1lBQ3BCLGFBQWEsRUFBRSxvQkFBb0I7U0FDcEMsQ0FBQyxDQUFDO0lBQ0wsQ0FBQztJQUVELEtBQUssQ0FBQyxPQUFnQjtRQUNwQixJQUFJLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxPQUFPLENBQUMsQ0FBQztJQUM3QixDQUFDO0lBRU8sTUFBTSxDQUFDLE9BQWU7SUFDOUIsQ0FBQzs7OztZQWhFRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7OztZQUpxQixhQUFhO1lBRjFCLHlCQUF5QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEFjdGl2ZVRvYXN0LCBUb2FzdHJTZXJ2aWNlIH0gZnJvbSAnbmd4LXRvYXN0cic7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBNZXNzYWdlU2VydmljZSB7XHJcbiAgdG9hc3RlclRpbWUgPSAyMDAwO1xyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSB0b2FzdHI6IFRvYXN0clNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZVxyXG5cclxuICApIHtcclxuXHJcbiAgfVxyXG5cclxuICBTdWNjZXNzKG1lc3NhZ2U6IHN0cmluZywgaGVhZGVyPzogc3RyaW5nKSB7XHJcbiAgICB0aGlzLnRvYXN0ci5zdWNjZXNzKG1lc3NhZ2UsIGhlYWRlciwge1xyXG4gICAgICB0aW1lT3V0OiBwYXJzZUludCh0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNldHRpbmdzLnRvYXN0ZXJEaXNwbGF5VGltZSwgMCksXHJcbiAgICAgIHBvc2l0aW9uQ2xhc3M6ICd0b2FzdC1ib3R0b20tcmlnaHQnLFxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBFcnJvcihtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZywgc291cmNlPzogc3RyaW5nKSB7XHJcbiAgICB2YXIgdG9hc3RlckRpc3BsYXlUaW1lID0gXCIyMDAwXCI7XHJcblxyXG4gICAgbGV0IGFjdGl2ZVRvYXN0ID0gdGhpcy50b2FzdHIuZXJyb3IobWVzc2FnZSwgaGVhZGVyLCB7XHJcbiAgICAgIGRpc2FibGVUaW1lT3V0OiB0cnVlLFxyXG4gICAgICBwb3NpdGlvbkNsYXNzOiAndG9hc3QtdG9wLWZ1bGwtd2lkdGgnLFxyXG5cclxuICAgIH0pO1xyXG4gICAgYWN0aXZlVG9hc3Qub25IaWRkZW4uc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0cnkge1xyXG4gICAgICAgIGlmICh3aW5kb3cuZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoc291cmNlKSAhPSBudWxsKSB7XHJcbiAgICAgICAgICBpZiAod2luZG93LmRvY3VtZW50LmdldEVsZW1lbnRCeUlkKHNvdXJjZSkuZ2V0RWxlbWVudHNCeVRhZ05hbWUoJ2lucHV0JylbMF0gIT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgICAgICAgIHdpbmRvdy5kb2N1bWVudC5nZXRFbGVtZW50QnlJZChzb3VyY2UpLmdldEVsZW1lbnRzQnlUYWdOYW1lKCdpbnB1dCcpWzBdLmZvY3VzKCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBlbHNlIHtcclxuICAgICAgICAgICAgd2luZG93LmRvY3VtZW50LmdldEVsZW1lbnRCeUlkKHNvdXJjZSkuZm9jdXMoKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0gY2F0Y2ggKGV4KSB7XHJcbiAgICAgICAgY29uc29sZS5sb2coZXgpO1xyXG4gICAgICB9XHJcblxyXG4gICAgfSlcclxuICB9XHJcblxyXG4gIFdhcm5pbmcobWVzc2FnZTogc3RyaW5nLCBoZWFkZXI/OiBzdHJpbmcpIHtcclxuICAgIHRoaXMudG9hc3RyLndhcm5pbmcobWVzc2FnZSwgaGVhZGVyLCB7XHJcbiAgICAgIGRpc2FibGVUaW1lT3V0OiB0cnVlLFxyXG4gICAgICBwb3NpdGlvbkNsYXNzOiAndG9hc3QtdG9wLWZ1bGwnLFxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBJbmZvKG1lc3NhZ2U6IHN0cmluZywgaGVhZGVyPzogc3RyaW5nKSB7XHJcbiAgICB0aGlzLnRvYXN0ci5pbmZvKG1lc3NhZ2UsIGhlYWRlciwge1xyXG4gICAgICBkaXNhYmxlVGltZU91dDogdHJ1ZSxcclxuICAgICAgcG9zaXRpb25DbGFzczogJ3RvYXN0LWJvdHRvbS1yaWdodCcsXHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIENsZWFyKHRvYXN0SWQ/OiBudW1iZXIpIHtcclxuICAgIHRoaXMudG9hc3RyLmNsZWFyKHRvYXN0SWQpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBDdXN0b20obWVzc2FnZTogc3RyaW5nKSB7XHJcbiAgfVxyXG59XHJcbiJdfQ==