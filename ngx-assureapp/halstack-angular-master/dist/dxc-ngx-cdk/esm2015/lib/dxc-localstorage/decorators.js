import { filter } from 'rxjs/operators';
import { LocalStorageService } from '../services/localstorage/dxc-localstorage.service';
import { StorageEventService } from '../services/localstorage/storage-event.service';
import { constructKey } from './utils';
import { DefaultSerializer } from '../helpers/localStorage/default-serializer';
/**
 * Provides a decoarator to bind a property directly to a storage value.
 * @param options configuration used for the decoarator
 */
export function DxcLocalStorage(options) {
    return function (target, propertyDescription) {
        var _a;
        const key = !!options && !!options.key ? options.key : propertyDescription;
        const prefix = !!options && !!options.prefix ? options.prefix : null;
        const storage = (_a = options === null || options === void 0 ? void 0 : options.storage) !== null && _a !== void 0 ? _a : localStorage;
        const service = new LocalStorageService(new DefaultSerializer(), {
            prefix: prefix,
            storage: storage
        });
        const eventService = new StorageEventService();
        eventService.stream.pipe(filter((ev) => ev.key && ev.key.indexOf(constructKey(key, prefix)) >= 0))
            .subscribe((ev) => {
            if (!!ev.newValue && typeof ev.newValue === 'string') {
                if (ev.newValue !== 'null') {
                    target[propertyDescription] = ev.newValue;
                }
                else {
                    target[propertyDescription] = !!options.nullTransformer ? options.nullTransformer() : null;
                }
            }
        });
        Object.defineProperty(target, propertyDescription, {
            get: function () {
                const storageValue = service.get(key, prefix);
                return storageValue == null && !!options.nullTransformer ? options.nullTransformer() : storageValue;
            },
            set: function (value) {
                service.set(key, value, prefix);
            }
        });
    };
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGVjb3JhdG9ycy5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWxvY2Fsc3RvcmFnZS9kZWNvcmF0b3JzLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUd4QyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtREFBbUQsQ0FBQztBQUN4RixPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxnREFBZ0QsQ0FBQztBQUNyRixPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLDRDQUE0QyxDQUFDO0FBRS9FOzs7R0FHRztBQUNILE1BQU0sVUFBVSxlQUFlLENBQUMsT0FBdUI7SUFDckQsT0FBTyxVQUFVLE1BQWMsRUFBRSxtQkFBMkI7O1FBRTFELE1BQU0sR0FBRyxHQUFHLENBQUMsQ0FBQyxPQUFPLElBQUksQ0FBQyxDQUFDLE9BQU8sQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLE9BQU8sQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLG1CQUFtQixDQUFDO1FBQzNFLE1BQU0sTUFBTSxHQUFHLENBQUMsQ0FBQyxPQUFPLElBQUksQ0FBQyxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQztRQUNyRSxNQUFNLE9BQU8sU0FBRyxPQUFPLGFBQVAsT0FBTyx1QkFBUCxPQUFPLENBQUUsT0FBTyxtQ0FBSSxZQUFZLENBQUM7UUFFakQsTUFBTSxPQUFPLEdBQXdCLElBQUksbUJBQW1CLENBQUMsSUFBSSxpQkFBaUIsRUFBRSxFQUNsRjtZQUNFLE1BQU0sRUFBRSxNQUFNO1lBQ2QsT0FBTyxFQUFFLE9BQU87U0FDakIsQ0FBQyxDQUFDO1FBR0wsTUFBTSxZQUFZLEdBQXdCLElBQUksbUJBQW1CLEVBQUUsQ0FBQztRQUNwRSxZQUFZLENBQUMsTUFBTSxDQUFDLElBQUksQ0FDdEIsTUFBTSxDQUFDLENBQUMsRUFBZ0IsRUFBRSxFQUFFLENBQUMsRUFBRSxDQUFDLEdBQUcsSUFBSSxFQUFFLENBQUMsR0FBRyxDQUFDLE9BQU8sQ0FBQyxZQUFZLENBQUMsR0FBRyxFQUFFLE1BQU0sQ0FBQyxDQUFDLElBQUksQ0FBQyxDQUFDLENBQ3ZGO2FBQ0UsU0FBUyxDQUFDLENBQUMsRUFBZ0IsRUFBRSxFQUFFO1lBQzlCLElBQUksQ0FBQyxDQUFDLEVBQUUsQ0FBQyxRQUFRLElBQUksT0FBTyxFQUFFLENBQUMsUUFBUSxLQUFLLFFBQVEsRUFBRTtnQkFDcEQsSUFBSSxFQUFFLENBQUMsUUFBUSxLQUFLLE1BQU0sRUFBRTtvQkFDMUIsTUFBTSxDQUFDLG1CQUFtQixDQUFDLEdBQUcsRUFBRSxDQUFDLFFBQVEsQ0FBQztpQkFDM0M7cUJBQU07b0JBQ0wsTUFBTSxDQUFDLG1CQUFtQixDQUFDLEdBQUcsQ0FBQyxDQUFDLE9BQU8sQ0FBQyxlQUFlLENBQUMsQ0FBQyxDQUFDLE9BQU8sQ0FBQyxlQUFlLEVBQUUsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDO2lCQUM1RjthQUNGO1FBQ0gsQ0FBQyxDQUFDLENBQUM7UUFFTCxNQUFNLENBQUMsY0FBYyxDQUFDLE1BQU0sRUFBRSxtQkFBbUIsRUFBRTtZQUNqRCxHQUFHLEVBQUU7Z0JBQ0gsTUFBTSxZQUFZLEdBQUcsT0FBTyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsTUFBTSxDQUFDLENBQUM7Z0JBQzlDLE9BQU8sWUFBWSxJQUFJLElBQUksSUFBSSxDQUFDLENBQUMsT0FBTyxDQUFDLGVBQWUsQ0FBQyxDQUFDLENBQUMsT0FBTyxDQUFDLGVBQWUsRUFBRSxDQUFDLENBQUMsQ0FBQyxZQUFZLENBQUM7WUFDdEcsQ0FBQztZQUNELEdBQUcsRUFBRSxVQUFVLEtBQVU7Z0JBQ3ZCLE9BQU8sQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLEtBQUssRUFBRSxNQUFNLENBQUMsQ0FBQztZQUNsQyxDQUFDO1NBQ0YsQ0FBQyxDQUFDO0lBQ0wsQ0FBQyxDQUFDO0FBQ0osQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IGZpbHRlciB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuXHJcbmltcG9ydCB7IERlY29yYXRvck9wdHMgfSBmcm9tICcuLi9tb2RlbHMvbG9jYWxzdG9yYWdlL2RlY29yYXRvci1vcHRpb25zJztcclxuaW1wb3J0IHsgTG9jYWxTdG9yYWdlU2VydmljZSB9IGZyb20gJy4uL3NlcnZpY2VzL2xvY2Fsc3RvcmFnZS9keGMtbG9jYWxzdG9yYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBTdG9yYWdlRXZlbnRTZXJ2aWNlIH0gZnJvbSAnLi4vc2VydmljZXMvbG9jYWxzdG9yYWdlL3N0b3JhZ2UtZXZlbnQuc2VydmljZSc7XHJcbmltcG9ydCB7IGNvbnN0cnVjdEtleSB9IGZyb20gJy4vdXRpbHMnO1xyXG5pbXBvcnQgeyBEZWZhdWx0U2VyaWFsaXplciB9IGZyb20gJy4uL2hlbHBlcnMvbG9jYWxTdG9yYWdlL2RlZmF1bHQtc2VyaWFsaXplcic7XHJcblxyXG4vKipcclxuICogUHJvdmlkZXMgYSBkZWNvYXJhdG9yIHRvIGJpbmQgYSBwcm9wZXJ0eSBkaXJlY3RseSB0byBhIHN0b3JhZ2UgdmFsdWUuXHJcbiAqIEBwYXJhbSBvcHRpb25zIGNvbmZpZ3VyYXRpb24gdXNlZCBmb3IgdGhlIGRlY29hcmF0b3JcclxuICovXHJcbmV4cG9ydCBmdW5jdGlvbiBEeGNMb2NhbFN0b3JhZ2Uob3B0aW9ucz86IERlY29yYXRvck9wdHMpIHtcclxuICByZXR1cm4gZnVuY3Rpb24gKHRhcmdldDogT2JqZWN0LCBwcm9wZXJ0eURlc2NyaXB0aW9uOiBzdHJpbmcpIHtcclxuXHJcbiAgICBjb25zdCBrZXkgPSAhIW9wdGlvbnMgJiYgISFvcHRpb25zLmtleSA/IG9wdGlvbnMua2V5IDogcHJvcGVydHlEZXNjcmlwdGlvbjtcclxuICAgIGNvbnN0IHByZWZpeCA9ICEhb3B0aW9ucyAmJiAhIW9wdGlvbnMucHJlZml4ID8gb3B0aW9ucy5wcmVmaXggOiBudWxsO1xyXG4gICAgY29uc3Qgc3RvcmFnZSA9IG9wdGlvbnM/LnN0b3JhZ2UgPz8gbG9jYWxTdG9yYWdlO1xyXG5cclxuICAgIGNvbnN0IHNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UgPSBuZXcgTG9jYWxTdG9yYWdlU2VydmljZShuZXcgRGVmYXVsdFNlcmlhbGl6ZXIoKSxcclxuICAgICAge1xyXG4gICAgICAgIHByZWZpeDogcHJlZml4LFxyXG4gICAgICAgIHN0b3JhZ2U6IHN0b3JhZ2VcclxuICAgICAgfSk7XHJcblxyXG5cclxuICAgIGNvbnN0IGV2ZW50U2VydmljZTogU3RvcmFnZUV2ZW50U2VydmljZSA9IG5ldyBTdG9yYWdlRXZlbnRTZXJ2aWNlKCk7XHJcbiAgICBldmVudFNlcnZpY2Uuc3RyZWFtLnBpcGUoXHJcbiAgICAgIGZpbHRlcigoZXY6IFN0b3JhZ2VFdmVudCkgPT4gZXYua2V5ICYmIGV2LmtleS5pbmRleE9mKGNvbnN0cnVjdEtleShrZXksIHByZWZpeCkpID49IDApXHJcbiAgICApXHJcbiAgICAgIC5zdWJzY3JpYmUoKGV2OiBTdG9yYWdlRXZlbnQpID0+IHtcclxuICAgICAgICBpZiAoISFldi5uZXdWYWx1ZSAmJiB0eXBlb2YgZXYubmV3VmFsdWUgPT09ICdzdHJpbmcnKSB7XHJcbiAgICAgICAgICBpZiAoZXYubmV3VmFsdWUgIT09ICdudWxsJykge1xyXG4gICAgICAgICAgICB0YXJnZXRbcHJvcGVydHlEZXNjcmlwdGlvbl0gPSBldi5uZXdWYWx1ZTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIHRhcmdldFtwcm9wZXJ0eURlc2NyaXB0aW9uXSA9ICEhb3B0aW9ucy5udWxsVHJhbnNmb3JtZXIgPyBvcHRpb25zLm51bGxUcmFuc2Zvcm1lcigpIDogbnVsbDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG5cclxuICAgIE9iamVjdC5kZWZpbmVQcm9wZXJ0eSh0YXJnZXQsIHByb3BlcnR5RGVzY3JpcHRpb24sIHtcclxuICAgICAgZ2V0OiBmdW5jdGlvbiAoKSB7XHJcbiAgICAgICAgY29uc3Qgc3RvcmFnZVZhbHVlID0gc2VydmljZS5nZXQoa2V5LCBwcmVmaXgpO1xyXG4gICAgICAgIHJldHVybiBzdG9yYWdlVmFsdWUgPT0gbnVsbCAmJiAhIW9wdGlvbnMubnVsbFRyYW5zZm9ybWVyID8gb3B0aW9ucy5udWxsVHJhbnNmb3JtZXIoKSA6IHN0b3JhZ2VWYWx1ZTtcclxuICAgICAgfSxcclxuICAgICAgc2V0OiBmdW5jdGlvbiAodmFsdWU6IGFueSkge1xyXG4gICAgICAgIHNlcnZpY2Uuc2V0KGtleSwgdmFsdWUsIHByZWZpeCk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH07XHJcbn1cclxuIl19