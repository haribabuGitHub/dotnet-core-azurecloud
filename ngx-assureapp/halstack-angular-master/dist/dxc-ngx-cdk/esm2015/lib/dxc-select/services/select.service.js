import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import * as i0 from "@angular/core";
export class SelectService {
    constructor() {
        /** This value is used when a new option is chosen in a controlled and multiple select */
        this.selected = new BehaviorSubject(null);
        this.iconPosition = new BehaviorSubject("before");
    }
}
SelectService.ɵprov = i0.ɵɵdefineInjectable({ factory: function SelectService_Factory() { return new SelectService(); }, token: SelectService, providedIn: "root" });
SelectService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
SelectService.ctorParameters = () => [];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VsZWN0LnNlcnZpY2UuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1zZWxlY3Qvc2VydmljZXMvc2VsZWN0LnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzQyxPQUFPLEVBQUUsZUFBZSxFQUFjLE1BQU0sTUFBTSxDQUFDOztBQUtuRCxNQUFNLE9BQU8sYUFBYTtJQUV4QjtRQUVBLHlGQUF5RjtRQUNsRixhQUFRLEdBQXlCLElBQUksZUFBZSxDQUFDLElBQUksQ0FBQyxDQUFDO1FBRTNELGlCQUFZLEdBQTRCLElBQUksZUFBZSxDQUFDLFFBQVEsQ0FBQyxDQUFDO0lBTDdELENBQUM7Ozs7WUFMbEIsVUFBVSxTQUFDO2dCQUNWLFVBQVUsRUFBRSxNQUFNO2FBQ25CIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QsIE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIFNlbGVjdFNlcnZpY2Uge1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICAvKiogVGhpcyB2YWx1ZSBpcyB1c2VkIHdoZW4gYSBuZXcgb3B0aW9uIGlzIGNob3NlbiBpbiBhIGNvbnRyb2xsZWQgYW5kIG11bHRpcGxlIHNlbGVjdCAqL1xyXG4gIHB1YmxpYyBzZWxlY3RlZDogQmVoYXZpb3JTdWJqZWN0PGFueT4gPSBuZXcgQmVoYXZpb3JTdWJqZWN0KG51bGwpO1xyXG5cclxuICBwdWJsaWMgaWNvblBvc2l0aW9uOiBCZWhhdmlvclN1YmplY3Q8c3RyaW5nPiA9IG5ldyBCZWhhdmlvclN1YmplY3QoXCJiZWZvcmVcIik7XHJcbiAgXHJcbn1cclxuIl19