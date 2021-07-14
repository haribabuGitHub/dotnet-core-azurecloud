import { Pipe } from '@angular/core';
import { DateHelper } from '../../helpers/date/date-helper';
export class FormatterPipe {
    constructor(dateHelper) {
        this.dateHelper = dateHelper;
        this.formatDate = (value, format) => {
            return this.dateHelper.convertDateToControlFormat(value, format);
        };
    }
    transform(value, args) {
        let returnValue = value;
        if (args) {
            switch (args.type) {
                case 'date':
                    returnValue = this.formatDate(value, args.format);
                    break;
            }
        }
        return returnValue;
    }
}
FormatterPipe.decorators = [
    { type: Pipe, args: [{
                name: 'formatter'
            },] }
];
FormatterPipe.ctorParameters = () => [
    { type: DateHelper }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZm9ybWF0dGVyLnBpcGUuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1jcnVkLXRhYmxlL2RhdGEtZm9ybWF0dGVyL2Zvcm1hdHRlci5waXBlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQ3BELE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUk1RCxNQUFNLE9BQU8sYUFBYTtJQUN4QixZQUFvQixVQUFzQjtRQUF0QixlQUFVLEdBQVYsVUFBVSxDQUFZO1FBYzFDLGVBQVUsR0FBRyxDQUFDLEtBQUssRUFBRSxNQUFNLEVBQUUsRUFBRTtZQUM3QixPQUFPLElBQUksQ0FBQyxVQUFVLENBQUMsMEJBQTBCLENBQUMsS0FBSyxFQUFFLE1BQU0sQ0FBQyxDQUFDO1FBQ25FLENBQUMsQ0FBQTtJQWhCNkMsQ0FBQztJQUUvQyxTQUFTLENBQUMsS0FBVSxFQUFFLElBQVM7UUFDN0IsSUFBSSxXQUFXLEdBQUcsS0FBSyxDQUFDO1FBQ3hCLElBQUksSUFBSSxFQUFFO1lBQ1IsUUFBUSxJQUFJLENBQUMsSUFBSSxFQUFFO2dCQUNqQixLQUFLLE1BQU07b0JBQ1QsV0FBVyxHQUFHLElBQUksQ0FBQyxVQUFVLENBQUMsS0FBSyxFQUFFLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztvQkFDbEQsTUFBTTthQUNUO1NBQ0Y7UUFDRCxPQUFPLFdBQVcsQ0FBQztJQUNyQixDQUFDOzs7WUFoQkYsSUFBSSxTQUFDO2dCQUNKLElBQUksRUFBRSxXQUFXO2FBQ2xCOzs7WUFIUSxVQUFVIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgUGlwZSwgUGlwZVRyYW5zZm9ybSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBEYXRlSGVscGVyIH0gZnJvbSAnLi4vLi4vaGVscGVycy9kYXRlL2RhdGUtaGVscGVyJztcclxuQFBpcGUoe1xyXG4gIG5hbWU6ICdmb3JtYXR0ZXInXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBGb3JtYXR0ZXJQaXBlIGltcGxlbWVudHMgUGlwZVRyYW5zZm9ybSB7XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBkYXRlSGVscGVyOiBEYXRlSGVscGVyKSB7IH1cclxuXHJcbiAgdHJhbnNmb3JtKHZhbHVlOiBhbnksIGFyZ3M6IGFueSk6IGFueSB7XHJcbiAgICBsZXQgcmV0dXJuVmFsdWUgPSB2YWx1ZTtcclxuICAgIGlmIChhcmdzKSB7XHJcbiAgICAgIHN3aXRjaCAoYXJncy50eXBlKSB7XHJcbiAgICAgICAgY2FzZSAnZGF0ZSc6XHJcbiAgICAgICAgICByZXR1cm5WYWx1ZSA9IHRoaXMuZm9ybWF0RGF0ZSh2YWx1ZSwgYXJncy5mb3JtYXQpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHJldHVybiByZXR1cm5WYWx1ZTtcclxuICB9XHJcblxyXG4gIGZvcm1hdERhdGUgPSAodmFsdWUsIGZvcm1hdCkgPT4ge1xyXG4gICAgcmV0dXJuIHRoaXMuZGF0ZUhlbHBlci5jb252ZXJ0RGF0ZVRvQ29udHJvbEZvcm1hdCh2YWx1ZSwgZm9ybWF0KTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==