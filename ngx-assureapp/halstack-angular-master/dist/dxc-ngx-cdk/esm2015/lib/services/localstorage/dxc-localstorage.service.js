import { Injectable, Inject } from '@angular/core';
import { PromisableService } from './promisable.service';
import { defaultConfig, constructKey, isSerializer } from '../../dxc-localstorage/utils';
import { DXC_LOCAL_STORAGE_CONFIG } from '../../helpers/localstorage/storage-config';
import { DXC_LOCAL_STORAGE_SERIALIZER } from '../../helpers/localstorage/storage-serializer';
import * as i0 from "@angular/core";
import * as i1 from "../../helpers/localstorage/storage-serializer";
import * as i2 from "../../helpers/localstorage/storage-config";
/**
 * Provides a service to access the localstorage.
 */
export class LocalStorageService {
    /**
     * Creates a new instance.
     */
    constructor(defaultSerializer, config) {
        this.defaultSerializer = defaultSerializer;
        this.config = config;
        this.config = Object.assign(Object.assign({}, defaultConfig), config);
        this.storage = this.config.storage;
        this.promisable = new PromisableService(this.config, this.defaultSerializer);
    }
    /**
     * Returns a service variant based on Promises.
     */
    asPromisable() {
        return this.promisable;
    }
    /**
     * Gets the number of entries in the applications local storage.
     */
    count() {
        try {
            return this.storage.length;
        }
        catch (error) {
            console.error(error);
        }
    }
    /**
     * Returns the nth (defined by the index parameter) key in the storage.
     * The order of keys is user-agent defined, so you should not rely on it.
     * @param index   An integer representing the number of the key you want to get the name of. This is a zero-based index.
     */
    getKey(index) {
        if (index < 0) {
            console.error(new Error('index has to be 0 or greater'));
        }
        try {
            return this.storage.key(index);
        }
        catch (error) {
            console.error(error);
        }
    }
    /**
     * Adds the value with the given key or updates an existing entry.
     * @param key     Key to store.
     * @param value   Value to store.
     * @param prefixOrSerializer  Optional prefix or serializer to overwrite the configured one.
     * @param serializer  Optional serilizer.
     */
    set(key, value, prefixOrSerializer, serializer) {
        const prefix = typeof prefixOrSerializer === 'string' ? prefixOrSerializer : undefined;
        serializer = isSerializer(prefixOrSerializer)
            ? prefixOrSerializer
            : !!serializer
                ? serializer
                : this.defaultSerializer;
        if (this.config.allowNull ||
            (!this.config.allowNull &&
                value !== 'null' &&
                value !== null &&
                value !== undefined)) {
            this.storage.setItem(constructKey(key, prefix, this.config.prefix, this.config.delimiter), serializer.serialize(value));
        }
        else {
            this.remove(key, prefix);
        }
    }
    /**
     * Gets the entry specified by the given key or null.
     * @param key     Key identifying the wanted entry.
     * @param prefixOrSerializer  Optional prefix or serializer to overwrite the configured one.
     * @param serializer  Optional serilizer.
     */
    get(key, prefixOrSerializer, serializer) {
        const prefix = typeof prefixOrSerializer === 'string' ? prefixOrSerializer : undefined;
        serializer = isSerializer(prefixOrSerializer)
            ? prefixOrSerializer
            : !!serializer
                ? serializer
                : this.defaultSerializer;
        try {
            return serializer.deserialize(this.storage.getItem(constructKey(key, prefix, this.config.prefix, this.config.delimiter)));
        }
        catch (error) {
            console.error(error);
        }
    }
    /**
     * Removes the entry specified by the given key.
     * @param key     Key identifying the entry to remove.
     * @param prefix  Optional prefix to overwrite the configured one.
     */
    remove(key, prefix) {
        try {
            this.storage.removeItem(constructKey(key, prefix, this.config.prefix, this.config.delimiter));
        }
        catch (error) {
            console.error(error);
        }
    }
    /**
     * Clears all entries of the applications local storage.
     */
    clear() {
        try {
            this.storage.clear();
        }
        catch (error) {
            console.error(error);
        }
    }
}
LocalStorageService.ɵprov = i0.ɵɵdefineInjectable({ factory: function LocalStorageService_Factory() { return new LocalStorageService(i0.ɵɵinject(i1.DXC_LOCAL_STORAGE_SERIALIZER), i0.ɵɵinject(i2.DXC_LOCAL_STORAGE_CONFIG)); }, token: LocalStorageService, providedIn: "root" });
LocalStorageService.decorators = [
    { type: Injectable, args: [{ providedIn: 'root' },] }
];
LocalStorageService.ctorParameters = () => [
    { type: undefined, decorators: [{ type: Inject, args: [DXC_LOCAL_STORAGE_SERIALIZER,] }] },
    { type: undefined, decorators: [{ type: Inject, args: [DXC_LOCAL_STORAGE_CONFIG,] }] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxvY2Fsc3RvcmFnZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9sb2NhbHN0b3JhZ2UvZHhjLWxvY2Fsc3RvcmFnZS5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBR25ELE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ3pELE9BQU8sRUFBRSxhQUFhLEVBQUUsWUFBWSxFQUFFLFlBQVksRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBQ3pGLE9BQU8sRUFBRSx3QkFBd0IsRUFBRSxNQUFNLDJDQUEyQyxDQUFDO0FBQ3JGLE9BQU8sRUFBRSw0QkFBNEIsRUFBRSxNQUFNLCtDQUErQyxDQUFDOzs7O0FBRzdGOztHQUVHO0FBRUgsTUFBTSxPQUFPLG1CQUFtQjtJQUs5Qjs7T0FFRztJQUNILFlBQ3lELGlCQUFvQyxFQUN6QyxNQUFxQztRQURoQyxzQkFBaUIsR0FBakIsaUJBQWlCLENBQW1CO1FBQ3pDLFdBQU0sR0FBTixNQUFNLENBQStCO1FBRXZGLElBQUksQ0FBQyxNQUFNLG1DQUFRLGFBQWEsR0FBSyxNQUFNLENBQUUsQ0FBQztRQUM5QyxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDO1FBRW5DLElBQUksQ0FBQyxVQUFVLEdBQUcsSUFBSSxpQkFBaUIsQ0FBQyxJQUFJLENBQUMsTUFBTSxFQUFFLElBQUksQ0FBQyxpQkFBaUIsQ0FBQyxDQUFDO0lBQy9FLENBQUM7SUFFRDs7T0FFRztJQUNJLFlBQVk7UUFDakIsT0FBTyxJQUFJLENBQUMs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QUFVLENBQUMsWUFBWSxDQUFDLEdBQUcsRUFBRSxNQUFNLEVBQUUsSUFBSSxDQUFDLE1BQU0sQ0FBQyxNQUFNLEVBQUUsSUFBSSxDQUFDLE1BQU0sQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDO1NBQy9GO1FBQUMsT0FBTyxLQUFLLEVBQUU7WUFDZCxPQUFPLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDO1NBQ3RCO0lBQ0gsQ0FBQztJQUVEOztPQUVHO0lBQ0ksS0FBSztRQUNWLElBQUk7WUFDRixJQUFJLENBQUMsT0FBTyxDQUFDLEtBQUssRUFBRSxDQUFDO1NBQ3RCO1FBQUMsT0FBTyxLQUFLLEVBQUU7WUFDZCxPQUFPLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDO1NBQ3RCO0lBQ0gsQ0FBQzs7OztZQXhLRixVQUFVLFNBQUMsRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFOzs7NENBVTdCLE1BQU0sU0FBQyw0QkFBNEI7NENBQ25DLE1BQU0sU0FBQyx3QkFBd0IiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlLCBJbmplY3QgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbmltcG9ydCB7IER4Y0xvY2Fsc3RvcmFnZUNvbmZpZ3VyYXRpb24gfSBmcm9tICcuLi8uLi9tb2RlbHMvbG9jYWxzdG9yYWdlL3N0b3JhZ2UtY29uZmlndXJhdGlvbic7XHJcbmltcG9ydCB7IFByb21pc2FibGVTZXJ2aWNlIH0gZnJvbSAnLi9wcm9taXNhYmxlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBkZWZhdWx0Q29uZmlnLCBjb25zdHJ1Y3RLZXksIGlzU2VyaWFsaXplciB9IGZyb20gJy4uLy4uL2R4Yy1sb2NhbHN0b3JhZ2UvdXRpbHMnO1xyXG5pbXBvcnQgeyBEWENfTE9DQUxfU1RPUkFHRV9DT05GSUcgfSBmcm9tICcuLi8uLi9oZWxwZXJzL2xvY2Fsc3RvcmFnZS9zdG9yYWdlLWNvbmZpZyc7XHJcbmltcG9ydCB7IERYQ19MT0NBTF9TVE9SQUdFX1NFUklBTElaRVIgfSBmcm9tICcuLi8uLi9oZWxwZXJzL2xvY2Fsc3RvcmFnZS9zdG9yYWdlLXNlcmlhbGl6ZXInO1xyXG5pbXBvcnQgeyBTdG9yYWdlU2VyaWFsaXplciB9IGZyb20gJy4uLy4uL21vZGVscy9sb2NhbHN0b3JhZ2Uvc3RvcmFnZS1zZXJpYWxpemVyJztcclxuXHJcbi8qKlxyXG4gKiBQcm92aWRlcyBhIHNlcnZpY2UgdG8gYWNjZXNzIHRoZSBsb2NhbHN0b3JhZ2UuXHJcbiAqL1xyXG5ASW5qZWN0YWJsZSh7IHByb3ZpZGVkSW46ICdyb290JyB9KVxyXG5leHBvcnQgY2xhc3MgTG9jYWxTdG9yYWdlU2VydmljZSB7XHJcblxyXG4gIHByaXZhdGUgcmVhZG9ubHkgcHJvbWlzYWJsZTogUHJvbWlzYWJsZVNlcnZpY2U7XHJcbiAgcHJpdmF0ZSByZWFkb25seSBzdG9yYWdlOiBTdG9yYWdlO1xyXG5cclxuICAvKipcclxuICAgKiBDcmVhdGVzIGEgbmV3IGluc3RhbmNlLlxyXG4gICAqL1xyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgQEluamVjdChEWENfTE9DQUxfU1RPUkFHRV9TRVJJQUxJWkVSKSBwcml2YXRlIHJlYWRvbmx5IGRlZmF1bHRTZXJpYWxpemVyOiBTdG9yYWdlU2VyaWFsaXplcixcclxuICAgIEBJbmplY3QoRFhDX0xPQ0FMX1NUT1JBR0VfQ09ORklHKSBwdWJsaWMgcmVhZG9ubHkgY29uZmlnPzogRHhjTG9jYWxzdG9yYWdlQ29uZmlndXJhdGlvblxyXG4gICkge1xyXG4gICAgdGhpcy5jb25maWcgPSB7IC4uLmRlZmF1bHRDb25maWcsIC4uLmNvbmZpZyB9O1xyXG4gICAgdGhpcy5zdG9yYWdlID0gdGhpcy5jb25maWcuc3RvcmFnZTtcclxuXHJcbiAgICB0aGlzLnByb21pc2FibGUgPSBuZXcgUHJvbWlzYWJsZVNlcnZpY2UodGhpcy5jb25maWcsIHRoaXMuZGVmYXVsdFNlcmlhbGl6ZXIpO1xyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogUmV0dXJucyBhIHNlcnZpY2UgdmFyaWFudCBiYXNlZCBvbiBQcm9taXNlcy5cclxuICAgKi9cclxuICBwdWJsaWMgYXNQcm9taXNhYmxlKCk6IFByb21pc2FibGVTZXJ2aWNlIHtcclxuICAgIHJldHVybiB0aGlzLnByb21pc2FibGU7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBHZXRzIHRoZSBudW1iZXIgb2YgZW50cmllcyBpbiB0aGUgYXBwbGljYXRpb25zIGxvY2FsIHN0b3JhZ2UuXHJcbiAgICovXHJcbiAgcHVibGljIGNvdW50KCk6IG51bWJlciB8IHVuZGVmaW5lZCB7XHJcbiAgICB0cnkge1xyXG4gICAgICByZXR1cm4gdGhpcy5zdG9yYWdlLmxlbmd0aDtcclxuICAgIH0gY2F0Y2ggKGVycm9yKSB7XHJcbiAgICAgIGNvbnNvbGUuZXJyb3IoZXJyb3IpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogUmV0dXJucyB0aGUgbnRoIChkZWZpbmVkIGJ5IHRoZSBpbmRleCBwYXJhbWV0ZXIpIGtleSBpbiB0aGUgc3RvcmFnZS5cclxuICAgKiBUaGUgb3JkZXIgb2Yga2V5cyBpcyB1c2VyLWFnZW50IGRlZmluZWQsIHNvIHlvdSBzaG91bGQgbm90IHJlbHkgb24gaXQuXHJcbiAgICogQHBhcmFtIGluZGV4ICAgQW4gaW50ZWdlciByZXByZXNlbnRpbmcgdGhlIG51bWJlciBvZiB0aGUga2V5IHlvdSB3YW50IHRvIGdldCB0aGUgbmFtZSBvZi4gVGhpcyBpcyBhIHplcm8tYmFzZWQgaW5kZXguXHJcbiAgICovXHJcbiAgcHVibGljIGdldEtleShpbmRleDogbnVtYmVyKTogc3RyaW5nIHwgbnVsbCB8IHVuZGVmaW5lZCB7XHJcbiAgICBpZiAoaW5kZXggPCAwKSB7XHJcbiAgICAgIGNvbnNvbGUuZXJyb3IobmV3IEVycm9yKCdpbmRleCBoYXMgdG8gYmUgMCBvciBncmVhdGVyJykpO1xyXG4gICAgfVxyXG4gICAgdHJ5IHtcclxuICAgICAgcmV0dXJuIHRoaXMuc3RvcmFnZS5rZXkoaW5kZXgpO1xyXG4gICAgfSBjYXRjaCAoZXJyb3IpIHtcclxuICAgICAgY29uc29sZS5lcnJvcihlcnJvcik7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBBZGRzIHRoZSB2YWx1ZSB3aXRoIHRoZSBnaXZlbiBrZXkgb3IgdXBkYXRlcyBhbiBleGlzdGluZyBlbnRyeS5cclxuICAgKiBAcGFyYW0ga2V5ICAgICBLZXkgdG8gc3RvcmUuXHJcbiAgICogQHBhcmFtIHZhbHVlICAgVmFsdWUgdG8gc3RvcmUuXHJcbiAgICogQHBhcmFtIHByZWZpeE9yU2VyaWFsaXplciAgT3B0aW9uYWwgcHJlZml4IG9yIHNlcmlhbGl6ZXIgdG8gb3ZlcndyaXRlIHRoZSBjb25maWd1cmVkIG9uZS5cclxuICAgKi9cclxuICBwdWJsaWMgc2V0KGtleTogc3RyaW5nLCB2YWx1ZTogYW55LCBwcmVmaXhPclNlcmlhbGl6ZXI/OiBzdHJpbmcgfCBTdG9yYWdlU2VyaWFsaXplcik6IHZvaWQ7XHJcbiAgLyoqXHJcbiAgICogQWRkcyB0aGUgdmFsdWUgd2l0aCB0aGUgZ2l2ZW4ga2V5IG9yIHVwZGF0ZXMgYW4gZXhpc3RpbmcgZW50cnkuXHJcbiAgICogQHBhcmFtIGtleSAgICAgS2V5IHRvIHN0b3JlLlxyXG4gICAqIEBwYXJhbSB2YWx1ZSAgIFZhbHVlIHRvIHN0b3JlLlxyXG4gICAqIEBwYXJhbSBwcmVmaXhPclNlcmlhbGl6ZXIgIHByZWZpeCBvciBzZXJpYWxpemVyIHRvIG92ZXJ3cml0ZSB0aGUgY29uZmlndXJlZCBvbmUuXHJcbiAgICovXHJcbiAgcHVibGljIHNldChrZXk6IHN0cmluZywgdmFsdWU6IGFueSwgcHJlZml4T3JTZXJpYWxpemVyOiBzdHJpbmcgfCBTdG9yYWdlU2VyaWFsaXplcik6IHZvaWQ7XHJcbiAgLyoqXHJcbiAgICogQWRkcyB0aGUgdmFsdWUgd2l0aCB0aGUgZ2l2ZW4ga2V5IG9yIHVwZGF0ZXMgYW4gZXhpc3RpbmcgZW50cnkuXHJcbiAgICogQHBhcmFtIGtleSAgICAgS2V5IHRvIHN0b3JlLlxyXG4gICAqIEBwYXJhbSB2YWx1ZSAgIFZhbHVlIHRvIHN0b3JlLlxyXG4gICAqIEBwYXJhbSBwcmVmaXggIE9wdGlvbmFsIHByZWZpeCB0byBvdmVyd3JpdGUgdGhlIGNvbmZpZ3VyZWQgb25lLlxyXG4gICAqIEBwYXJhbSBzZXJpYWxpemVyICBPcHRpb25hbCBzZXJpbGl6ZXIuXHJcbiAgICovXHJcbiAgcHVibGljIHNldChrZXk6IHN0cmluZywgdmFsdWU6IGFueSwgcHJlZml4OiBzdHJpbmcsIHNlcmlhbGl6ZXI6IFN0b3JhZ2VTZXJpYWxpemVyKTogdm9pZDtcclxuICAvKipcclxuICAgKiBBZGRzIHRoZSB2YWx1ZSB3aXRoIHRoZSBnaXZlbiBrZXkgb3IgdXBkYXRlcyBhbiBleGlzdGluZyBlbnRyeS5cclxuICAgKiBAcGFyYW0ga2V5ICAgICBLZXkgdG8gc3RvcmUuXHJcbiAgICogQHBhcmFtIHZhbHVlICAgVmFsdWUgdG8gc3RvcmUuXHJcbiAgICogQHBhcmFtIHByZWZpeE9yU2VyaWFsaXplciAgT3B0aW9uYWwgcHJlZml4IG9yIHNlcmlhbGl6ZXIgdG8gb3ZlcndyaXRlIHRoZSBjb25maWd1cmVkIG9uZS5cclxuICAgKiBAcGFyYW0gc2VyaWFsaXplciAgT3B0aW9uYWwgc2VyaWxpemVyLlxyXG4gICAqL1xyXG4gIHB1YmxpYyBzZXQoa2V5OiBzdHJpbmcsIHZhbHVlOiBhbnksIHByZWZpeE9yU2VyaWFsaXplcj86IHN0cmluZyB8IFN0b3JhZ2VTZXJpYWxpemVyLCBzZXJpYWxpemVyPzogU3RvcmFnZVNlcmlhbGl6ZXIpOiB2b2lkIHtcclxuXHJcbiAgICBjb25zdCBwcmVmaXggPSB0eXBlb2YgcHJlZml4T3JTZXJpYWxpemVyID09PSAnc3RyaW5nJyA/IHByZWZpeE9yU2VyaWFsaXplciA6IHVuZGVmaW5lZDtcclxuICAgIHNlcmlhbGl6ZXIgPSBpc1NlcmlhbGl6ZXIocHJlZml4T3JTZXJpYWxpemVyKVxyXG4gICAgICA/IChwcmVmaXhPclNlcmlhbGl6ZXIgYXMgU3RvcmFnZVNlcmlhbGl6ZXIpXHJcbiAgICAgIDogISFzZXJpYWxpemVyXHJcbiAgICAgICAgPyBzZXJpYWxpemVyXHJcbiAgICAgICAgOiB0aGlzLmRlZmF1bHRTZXJpYWxpemVyO1xyXG5cclxuICAgIGlmIChcclxuICAgICAgdGhpcy5jb25maWcuYWxsb3dOdWxsIHx8XHJcbiAgICAgICghdGhpcy5jb25maWcuYWxsb3dOdWxsICYmXHJcbiAgICAgICAgdmFsdWUgIT09ICdudWxsJyAmJlxyXG4gICAgICAgIHZhbHVlICE9PSBudWxsICYmXHJcbiAgICAgICAgdmFsdWUgIT09IHVuZGVmaW5lZClcclxuICAgICkge1xyXG4gICAgICB0aGlzLnN0b3JhZ2Uuc2V0SXRlbShjb25zdHJ1Y3RLZXkoa2V5LCBwcmVmaXgsIHRoaXMuY29uZmlnLnByZWZpeCwgdGhpcy5jb25maWcuZGVsaW1pdGVyKSwgc2VyaWFsaXplci5zZXJpYWxpemUodmFsdWUpKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMucmVtb3ZlKGtleSwgcHJlZml4KTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIEdldHMgdGhlIGVudHJ5IHNwZWNpZmllZCBieSB0aGUgZ2l2ZW4ga2V5IG9yIG51bGwuXHJcbiAgICogQHBhcmFtIGtleSAgICAgS2V5IGlkZW50aWZ5aW5nIHRoZSB3YW50ZWQgZW50cnkuXHJcbiAgICogQHBhcmFtIHByZWZpeE9yU2VyaWFsaXplciAgT3B0aW9uYWwgcHJlZml4IG9yIHNlcmlhbGl6ZXIgdG8gb3ZlcndyaXRlIHRoZSBjb25maWd1cmVkIG9uZS5cclxuICAgKiBAcGFyYW0gc2VyaWFsaXplciAgT3B0aW9uYWwgc2VyaWxpemVyLlxyXG4gICAqL1xyXG4gIHB1YmxpYyBnZXQoa2V5OiBzdHJpbmcsIHByZWZpeE9yU2VyaWFsaXplcj86IHN0cmluZyB8IFN0b3JhZ2VTZXJpYWxpemVyKTogYW55IHwgbnVsbCB8IHVuZGVmaW5lZDtcclxuICAvKipcclxuICAgKiBHZXRzIHRoZSBlbnRyeSBzcGVjaWZpZWQgYnkgdGhlIGdpdmVuIGtleSBvciBudWxsLlxyXG4gICAqIEBwYXJhbSBrZXkgICAgIEtleSBpZGVudGlmeWluZyB0aGUgd2FudGVkIGVudHJ5LlxyXG4gICAqIEBwYXJhbSBwcmVmaXhPclNlcmlhbGl6ZXIgIHByZWZpeCBvciBzZXJpYWxpemVyIHRvIG92ZXJ3cml0ZSB0aGUgY29uZmlndXJlZCBvbmUuXHJcbiAgICovXHJcbiAgcHVibGljIGdldChrZXk6IHN0cmluZywgcHJlZml4T3JTZXJpYWxpemVyOiBzdHJpbmcgfCBTdG9yYWdlU2VyaWFsaXplcik6IGFueSB8IG51bGwgfCB1bmRlZmluZWQ7XHJcbiAgLyoqXHJcbiAgICogR2V0cyB0aGUgZW50cnkgc3BlY2lmaWVkIGJ5IHRoZSBnaXZlbiBrZXkgb3IgbnVsbC5cclxuICAgKiBAcGFyYW0ga2V5ICAgICBLZXkgaWRlbnRpZnlpbmcgdGhlIHdhbnRlZCBlbnRyeS5cclxuICAgKiBAcGFyYW0gcHJlZml4ICBwcmVmaXggb3Igc2VyaWFsaXplciB0byBvdmVyd3JpdGUgdGhlIGNvbmZpZ3VyZWQgb25lLlxyXG4gICAqIEBwYXJhbSBzZXJpYWxpemVyIHNlcmlsaXplci5cclxuICAgKi9cclxuICBwdWJsaWMgZ2V0KGtleTogc3RyaW5nLCBwcmVmaXg6IHN0cmluZywgc2VyaWFsaXplcjogU3RvcmFnZVNlcmlhbGl6ZXIpOiBhbnkgfCBudWxsIHwgdW5kZWZpbmVkO1xyXG4gIC8qKlxyXG4gICAqIEdldHMgdGhlIGVudHJ5IHNwZWNpZmllZCBieSB0aGUgZ2l2ZW4ga2V5IG9yIG51bGwuXHJcbiAgICogQHBhcmFtIGtleSAgICAgS2V5IGlkZW50aWZ5aW5nIHRoZSB3YW50ZWQgZW50cnkuXHJcbiAgICogQHBhcmFtIHByZWZpeE9yU2VyaWFsaXplciAgT3B0aW9uYWwgcHJlZml4IG9yIHNlcmlhbGl6ZXIgdG8gb3ZlcndyaXRlIHRoZSBjb25maWd1cmVkIG9uZS5cclxuICAgKiBAcGFyYW0gc2VyaWFsaXplciAgT3B0aW9uYWwgc2VyaWxpemVyLlxyXG4gICAqL1xyXG4gIHB1YmxpYyBnZXQoa2V5OiBzdHJpbmcsIHByZWZpeE9yU2VyaWFsaXplcj86IHN0cmluZyB8IFN0b3JhZ2VTZXJpYWxpemVyLCBzZXJpYWxpemVyPzogU3RvcmFnZVNlcmlhbGl6ZXIpOiBhbnkgfCBudWxsIHwgdW5kZWZpbmVkIHtcclxuXHJcbiAgICBjb25zdCBwcmVmaXggPSB0eXBlb2YgcHJlZml4T3JTZXJpYWxpemVyID09PSAnc3RyaW5nJyA/IHByZWZpeE9yU2VyaWFsaXplciA6IHVuZGVmaW5lZDtcclxuICAgIHNlcmlhbGl6ZXIgPSBpc1NlcmlhbGl6ZXIocHJlZml4T3JTZXJpYWxpemVyKVxyXG4gICAgICA/IChwcmVmaXhPclNlcmlhbGl6ZXIgYXMgU3RvcmFnZVNlcmlhbGl6ZXIpXHJcbiAgICAgIDogISFzZXJpYWxpemVyXHJcbiAgICAgICAgPyBzZXJpYWxpemVyXHJcbiAgICAgICAgOiB0aGlzLmRlZmF1bHRTZXJpYWxpemVyO1xyXG5cclxuICAgIHRyeSB7XHJcbiAgICAgIHJldHVybiBzZXJpYWxpemVyLmRlc2VyaWFsaXplKHRoaXMuc3RvcmFnZS5nZXRJdGVtKGNvbnN0cnVjdEtleShrZXksIHByZWZpeCwgdGhpcy5jb25maWcucHJlZml4LCB0aGlzLmNvbmZpZy5kZWxpbWl0ZXIpKSk7XHJcbiAgICB9IGNhdGNoIChlcnJvcikge1xyXG4gICAgICBjb25zb2xlLmVycm9yKGVycm9yKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIFJlbW92ZXMgdGhlIGVudHJ5IHNwZWNpZmllZCBieSB0aGUgZ2l2ZW4ga2V5LlxyXG4gICAqIEBwYXJhbSBrZXkgICAgIEtleSBpZGVudGlmeWluZyB0aGUgZW50cnkgdG8gcmVtb3ZlLlxyXG4gICAqIEBwYXJhbSBwcmVmaXggIE9wdGlvbmFsIHByZWZpeCB0byBvdmVyd3JpdGUgdGhlIGNvbmZpZ3VyZWQgb25lLlxyXG4gICAqL1xyXG4gIHB1YmxpYyByZW1vdmUoa2V5OiBzdHJpbmcsIHByZWZpeD86IHN0cmluZyk6IHZvaWQge1xyXG4gICAgdHJ5IHtcclxuICAgICAgdGhpcy5zdG9yYWdlLnJlbW92ZUl0ZW0oY29uc3RydWN0S2V5KGtleSwgcHJlZml4LCB0aGlzLmNvbmZpZy5wcmVmaXgsIHRoaXMuY29uZmlnLmRlbGltaXRlcikpO1xyXG4gICAgfSBjYXRjaCAoZXJyb3IpIHtcclxuICAgICAgY29uc29sZS5lcnJvcihlcnJvcik7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBDbGVhcnMgYWxsIGVudHJpZXMgb2YgdGhlIGFwcGxpY2F0aW9ucyBsb2NhbCBzdG9yYWdlLlxyXG4gICAqL1xyXG4gIHB1YmxpYyBjbGVhcigpOiB2b2lkIHtcclxuICAgIHRyeSB7XHJcbiAgICAgIHRoaXMuc3RvcmFnZS5jbGVhcigpO1xyXG4gICAgfSBjYXRjaCAoZXJyb3IpIHtcclxuICAgICAgY29uc29sZS5lcnJvcihlcnJvcik7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==