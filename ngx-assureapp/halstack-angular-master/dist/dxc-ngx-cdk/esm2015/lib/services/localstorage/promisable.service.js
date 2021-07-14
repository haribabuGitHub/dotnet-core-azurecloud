import { constructKey, isSerializer } from '../../dxc-localstorage/utils';
/**
 * Provides a Promise based service to access the localstorage.
 */
export class PromisableService {
    /**
     * Creates a new instance
     */
    constructor(configuration, defaultSerializer) {
        this.configuration = configuration;
        this.defaultSerializer = defaultSerializer;
        this.storage = this.configuration.storage;
    }
    /**
     * Gets the number of entries in the applications local storage.
     */
    count() {
        return new Promise((resolve, reject) => {
            try {
                resolve(this.storage.length);
            }
            catch (error) {
                reject(error);
            }
        });
    }
    /**
     * Returns the nth (defined by the index parameter) key in the storage.
     * The order of keys is user-agent defined, so you should not rely on it.
     * @param index   An integer representing the number of the key you want to get the name of. This is a zero-based index.
     */
    getKey(index) {
        return new Promise((resolve, reject) => {
            if (index < 0) {
                reject(new Error('index has to be 0 or greater'));
            }
            try {
                resolve(this.storage.key(index));
            }
            catch (error) {
                reject(error);
            }
        });
    }
    set(key, value, prefixOrSerializer, serializer) {
        return new Promise((resolve, reject) => {
            try {
                const prefix = typeof prefixOrSerializer === 'string' ? prefixOrSerializer : undefined;
                serializer = isSerializer(prefixOrSerializer)
                    ? prefixOrSerializer
                    : !!serializer
                        ? serializer
                        : this.defaultSerializer;
                if (this.configuration.allowNull
                    || (!this.configuration.allowNull && value !== 'null' && value !== null && value !== undefined)) {
                    this.storage.setItem(constructKey(key, prefix, this.configuration.prefix, this.configuration.delimiter), serializer.serialize(value));
                }
                else {
                    return this.remove(key, prefix);
                }
                resolve(true);
            }
            catch (error) {
                reject(error);
            }
        });
    }
    get(key, prefixOrSerializer, serializer) {
        return new Promise((resolve, reject) => {
            try {
                const prefix = typeof prefixOrSerializer === 'string' ? prefixOrSerializer : undefined;
                serializer = isSerializer(prefixOrSerializer)
                    ? prefixOrSerializer
                    : !!serializer
                        ? serializer
                        : this.defaultSerializer;
                resolve(serializer.deserialize(this.storage.getItem(constructKey(key, prefix, this.configuration.prefix, this.configuration.delimiter))));
            }
            catch (error) {
                reject(error);
            }
        });
    }
    /**
     * Removes the entry specified by the given key.
     * @param key     Key identifying the entry to remove.
     * @param prefix  Optional prefix to overwrite the configured one.
     */
    remove(key, prefix) {
        return new Promise((resolve, reject) => {
            try {
                this.storage.removeItem(constructKey(key, prefix, this.configuration.prefix, this.configuration.delimiter));
                resolve(true);
            }
            catch (error) {
                reject(error);
            }
        });
    }
    /**
     * Clears all entries of the applications local storage.
     */
    clear() {
        return new Promise((resolve, reject) => {
            try {
                this.storage.clear();
                resolve(true);
            }
            catch (error) {
                reject(error);
            }
        });
    }
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicHJvbWlzYWJsZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9sb2NhbHN0b3JhZ2UvcHJvbWlzYWJsZS5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUVBLE9BQU8sRUFBRSxZQUFZLEVBQUUsWUFBWSxFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFFMUU7O0dBRUc7QUFDSCxNQUFNLE9BQU8saUJBQWlCO0lBSTVCOztPQUVHO0lBQ0gsWUFDbUIsYUFBMkMsRUFDM0MsaUJBQW9DO1FBRHBDLGtCQUFhLEdBQWIsYUFBYSxDQUE4QjtRQUMzQyxzQkFBaUIsR0FBakIsaUJBQWlCLENBQW1CO1FBRXJELElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxPQUFPLENBQUM7SUFDNUMsQ0FBQztJQUVEOztPQUVHO0lBQ0ksS0FBSztRQUNWLE9BQU8sSUFBSSxPQUFPLENBQUMsQ0FBQyxPQUFPLEVBQUUsTUFBTSxFQUFFLEVBQUU7WUFDckMsSUFBSTtnQkFDRixPQUFPLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQzthQUM5QjtZQUFDLE9BQU8sS0FBSyxFQUFFO2dCQUNkLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQzthQUNmO1FBQ0gsQ0FBQyxDQUFDLENBQUM7SUFDTCxDQUFDO0lBRUQ7Ozs7T0FJRztJQUNJLE1BQU0sQ0FBQyxLQUFhO1FBQ3pCLE9BQU8sSUFBSSxPQUFPLENBQWdCLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRSxFQUFFO1lBQ3BELElBQUksS0FBSyxHQUFHLENBQUMsRUFBRTtnQkFDYixNQUFNLENBQUMsSUFBSSxLQUFLLENBQUMsOEJBQThCLENBQUMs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O2dCQUNGLElBQUksQ0FBQyxPQUFPLENBQUMsVUFBVSxDQUFDLFlBQVksQ0FBQyxHQUFHLEVBQUUsTUFBTSxFQUFFLElBQUksQ0FBQyxhQUFhLENBQUMsTUFBTSxFQUFFLElBQUksQ0FBQyxhQUFhLENBQUMsU0FBUyxDQUFDLENBQUMsQ0FBQztnQkFDNUcsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDO2FBQ2Y7WUFBQyxPQUFPLEtBQUssRUFBRTtnQkFDZCxNQUFNLENBQUMsS0FBSyxDQUFDLENBQUM7YUFDZjtRQUNILENBQUMsQ0FBQyxDQUFDO0lBQ0wsQ0FBQztJQUVEOztPQUVHO0lBQ0ksS0FBSztRQUNWLE9BQU8sSUFBSSxPQUFPLENBQUMsQ0FBQyxPQUFPLEVBQUUsTUFBTSxFQUFFLEVBQUU7WUFDckMsSUFBSTtnQkFDRixJQUFJLENBQUMsT0FBTyxDQUFDLEtBQUssRUFBRSxDQUFDO2dCQUNyQixPQUFPLENBQUMsSUFBSSxDQUFDLENBQUM7YUFDZjtZQUFDLE9BQU8sS0FBSyxFQUFFO2dCQUNkLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQzthQUNmO1FBQ0gsQ0FBQyxDQUFDLENBQUM7SUFDTCxDQUFDO0NBQ0YiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBEeGNMb2NhbHN0b3JhZ2VDb25maWd1cmF0aW9uIH0gZnJvbSAnLi4vLi4vbW9kZWxzL2xvY2Fsc3RvcmFnZS9zdG9yYWdlLWNvbmZpZ3VyYXRpb24nO1xyXG5pbXBvcnQgeyBTdG9yYWdlU2VyaWFsaXplciB9IGZyb20gJy4uLy4uL21vZGVscy9sb2NhbHN0b3JhZ2Uvc3RvcmFnZS1zZXJpYWxpemVyJztcclxuaW1wb3J0IHsgY29uc3RydWN0S2V5LCBpc1NlcmlhbGl6ZXIgfSBmcm9tICcuLi8uLi9keGMtbG9jYWxzdG9yYWdlL3V0aWxzJztcclxuXHJcbi8qKlxyXG4gKiBQcm92aWRlcyBhIFByb21pc2UgYmFzZWQgc2VydmljZSB0byBhY2Nlc3MgdGhlIGxvY2Fsc3RvcmFnZS5cclxuICovXHJcbmV4cG9ydCBjbGFzcyBQcm9taXNhYmxlU2VydmljZSB7XHJcblxyXG4gIHByaXZhdGUgcmVhZG9ubHkgc3RvcmFnZTogU3RvcmFnZTtcclxuXHJcbiAgLyoqXHJcbiAgICogQ3JlYXRlcyBhIG5ldyBpbnN0YW5jZVxyXG4gICAqL1xyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSByZWFkb25seSBjb25maWd1cmF0aW9uOiBEeGNMb2NhbHN0b3JhZ2VDb25maWd1cmF0aW9uLFxyXG4gICAgcHJpdmF0ZSByZWFkb25seSBkZWZhdWx0U2VyaWFsaXplcjogU3RvcmFnZVNlcmlhbGl6ZXJcclxuICApIHtcclxuICAgIHRoaXMuc3RvcmFnZSA9IHRoaXMuY29uZmlndXJhdGlvbi5zdG9yYWdlO1xyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogR2V0cyB0aGUgbnVtYmVyIG9mIGVudHJpZXMgaW4gdGhlIGFwcGxpY2F0aW9ucyBsb2NhbCBzdG9yYWdlLlxyXG4gICAqL1xyXG4gIHB1YmxpYyBjb3VudCgpOiBQcm9taXNlPG51bWJlcj4ge1xyXG4gICAgcmV0dXJuIG5ldyBQcm9taXNlKChyZXNvbHZlLCByZWplY3QpID0+IHtcclxuICAgICAgdHJ5IHtcclxuICAgICAgICByZXNvbHZlKHRoaXMuc3RvcmFnZS5sZW5ndGgpO1xyXG4gICAgICB9IGNhdGNoIChlcnJvcikge1xyXG4gICAgICAgIHJlamVjdChlcnJvcik7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogUmV0dXJucyB0aGUgbnRoIChkZWZpbmVkIGJ5IHRoZSBpbmRleCBwYXJhbWV0ZXIpIGtleSBpbiB0aGUgc3RvcmFnZS5cclxuICAgKiBUaGUgb3JkZXIgb2Yga2V5cyBpcyB1c2VyLWFnZW50IGRlZmluZWQsIHNvIHlvdSBzaG91bGQgbm90IHJlbHkgb24gaXQuXHJcbiAgICogQHBhcmFtIGluZGV4ICAgQW4gaW50ZWdlciByZXByZXNlbnRpbmcgdGhlIG51bWJlciBvZiB0aGUga2V5IHlvdSB3YW50IHRvIGdldCB0aGUgbmFtZSBvZi4gVGhpcyBpcyBhIHplcm8tYmFzZWQgaW5kZXguXHJcbiAgICovXHJcbiAgcHVibGljIGdldEtleShpbmRleDogbnVtYmVyKTogUHJvbWlzZTxzdHJpbmcgfCBudWxsPiB7XHJcbiAgICByZXR1cm4gbmV3IFByb21pc2U8c3RyaW5nIHwgbnVsbD4oKHJlc29sdmUsIHJlamVjdCkgPT4ge1xyXG4gICAgICBpZiAoaW5kZXggPCAwKSB7XHJcbiAgICAgICAgcmVqZWN0KG5ldyBFcnJvcignaW5kZXggaGFzIHRvIGJlIDAgb3IgZ3JlYXRlcicpKTtcclxuICAgICAgfVxyXG4gICAgICB0cnkge1xyXG4gICAgICAgIHJlc29sdmUodGhpcy5zdG9yYWdlLmtleShpbmRleCkpO1xyXG4gICAgICB9IGNhdGNoIChlcnJvcikge1xyXG4gICAgICAgIHJlamVjdChlcnJvcik7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogQWRkcyB0aGUgdmFsdWUgd2l0aCB0aGUgZ2l2ZW4ga2V5IG9yIHVwZGF0ZXMgYW4gZXhpc3RpbmcgZW50cnkuXHJcbiAgICogQHBhcmFtIGtleSAgICAgS2V5IHRvIHN0b3JlLlxyXG4gICAqIEBwYXJhbSB2YWx1ZSAgIFZhbHVlIHRvIHN0b3JlLlxyXG4gICAqIEBwYXJhbSBwcmVmaXhPclNlcmlhbGl6ZXIgIE9wdGlvbmFsIHByZWZpeCBvciBzZXJpYWxpemVyIHRvIG92ZXJ3cml0ZSB0aGUgY29uZmlndXJlZCBvbmUuXHJcbiAgICogQHBhcmFtIHNlcmlhbGl6ZXIgIE9wdGlvbmFsIHNlcmlsaXplci5cclxuICAgKi9cclxuICBwdWJsaWMgc2V0KGtleTogc3RyaW5nLCB2YWx1ZTogYW55LCBwcmVmaXhPclNlcmlhbGl6ZXI/OiBzdHJpbmcgfCBTdG9yYWdlU2VyaWFsaXplcik6IFByb21pc2U8Ym9vbGVhbj47XHJcbiAgcHVibGljIHNldChrZXk6IHN0cmluZywgdmFsdWU6IGFueSwgcHJlZml4T3JTZXJpYWxpemVyOiBzdHJpbmcgfCBTdG9yYWdlU2VyaWFsaXplcik6IFByb21pc2U8Ym9vbGVhbj47XHJcbiAgcHVibGljIHNldChrZXk6IHN0cmluZywgdmFsdWU6IGFueSwgcHJlZml4T3JTZXJpYWxpemVyOiBzdHJpbmcsIHNlcmlhbGl6ZXI6IFN0b3JhZ2VTZXJpYWxpemVyKTogUHJvbWlzZTxib29sZWFuPjtcclxuICBwdWJsaWMgc2V0KGtleTogc3RyaW5nLCB2YWx1ZTogYW55LCBwcmVmaXhPclNlcmlhbGl6ZXI/OiBzdHJpbmcgfCBTdG9yYWdlU2VyaWFsaXplciwgc2VyaWFsaXplcj86IFN0b3JhZ2VTZXJpYWxpemVyKTogUHJvbWlzZTxib29sZWFuPiB7XHJcbiAgICByZXR1cm4gbmV3IFByb21pc2UoKHJlc29sdmUsIHJlamVjdCkgPT4ge1xyXG4gICAgICB0cnkge1xyXG5cclxuICAgICAgICBjb25zdCBwcmVmaXggPSB0eXBlb2YgcHJlZml4T3JTZXJpYWxpemVyID09PSAnc3RyaW5nJyA/IHByZWZpeE9yU2VyaWFsaXplciA6IHVuZGVmaW5lZDtcclxuICAgICAgICBzZXJpYWxpemVyID0gaXNTZXJpYWxpemVyKHByZWZpeE9yU2VyaWFsaXplcilcclxuICAgICAgICAgID8gKHByZWZpeE9yU2VyaWFsaXplciBhcyBTdG9yYWdlU2VyaWFsaXplcilcclxuICAgICAgICAgIDogISFzZXJpYWxpemVyXHJcbiAgICAgICAgICAgID8gc2VyaWFsaXplclxyXG4gICAgICAgICAgICA6IHRoaXMuZGVmYXVsdFNlcmlhbGl6ZXI7XHJcblxyXG4gICAgICAgIGlmICh0aGlzLmNvbmZpZ3VyYXRpb24uYWxsb3dOdWxsXHJcbiAgICAgICAgICB8fCAoIXRoaXMuY29uZmlndXJhdGlvbi5hbGxvd051bGwgJiYgdmFsdWUgIT09ICdudWxsJyAmJiB2YWx1ZSAhPT0gbnVsbCAmJiB2YWx1ZSAhPT0gdW5kZWZpbmVkKSkge1xyXG4gICAgICAgICAgdGhpcy5zdG9yYWdlLnNldEl0ZW0oY29uc3RydWN0S2V5KGtleSwgcHJlZml4LCB0aGlzLmNvbmZpZ3VyYXRpb24ucHJlZml4LCB0aGlzLmNvbmZpZ3VyYXRpb24uZGVsaW1pdGVyKSwgc2VyaWFsaXplci5zZXJpYWxpemUodmFsdWUpKTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgcmV0dXJuIHRoaXMucmVtb3ZlKGtleSwgcHJlZml4KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgcmVzb2x2ZSh0cnVlKTtcclxuICAgICAgfSBjYXRjaCAoZXJyb3IpIHtcclxuICAgICAgICByZWplY3QoZXJyb3IpO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIEdldHMgdGhlIGVudHJ5IHNwZWNpZmllZCBieSB0aGUgZ2l2ZW4ga2V5IG9yIG51bGwuXHJcbiAgICogQHBhcmFtIGtleSAgICAgS2V5IGlkZW50aWZ5aW5nIHRoZSB3YW50ZWQgZW50cnkuXHJcbiAgICogQHBhcmFtIHByZWZpeE9yU2VyaWFsaXplciAgT3B0aW9uYWwgcHJlZml4IG9yIHNlcmlhbGl6ZXIgdG8gb3ZlcndyaXRlIHRoZSBjb25maWd1cmVkIG9uZS5cclxuICAgKiBAcGFyYW0gc2VyaWFsaXplciAgT3B0aW9uYWwgc2VyaWxpemVyLlxyXG4gICAqL1xyXG4gIHB1YmxpYyBnZXQoa2V5OiBzdHJpbmcsIHByZWZpeE9yU2VyaWFsaXplcj86IHN0cmluZyB8IFN0b3JhZ2VTZXJpYWxpemVyKTogUHJvbWlzZTxhbnkgfCBudWxsIHwgdW5kZWZpbmVkPjtcclxuICBwdWJsaWMgZ2V0KGtleTogc3RyaW5nLCBwcmVmaXhPclNlcmlhbGl6ZXI6IHN0cmluZyB8IFN0b3JhZ2VTZXJpYWxpemVyKTogUHJvbWlzZTxhbnkgfCBudWxsIHwgdW5kZWZpbmVkPjtcclxuICBwdWJsaWMgZ2V0KGtleTogc3RyaW5nLCBwcmVmaXhPclNlcmlhbGl6ZXI6IHN0cmluZywgc2VyaWFsaXplcjogU3RvcmFnZVNlcmlhbGl6ZXIpOiBQcm9taXNlPGFueSB8IG51bGwgfCB1bmRlZmluZWQ+O1xyXG4gIHB1YmxpYyBnZXQoa2V5OiBzdHJpbmcsIHByZWZpeE9yU2VyaWFsaXplcj86IHN0cmluZyB8IFN0b3JhZ2VTZXJpYWxpemVyLCBzZXJpYWxpemVyPzogU3RvcmFnZVNlcmlhbGl6ZXIpOiBQcm9taXNlPGFueSB8IG51bGwgfCB1bmRlZmluZWQ+IHtcclxuICAgIHJldHVybiBuZXcgUHJvbWlzZTxhbnkgfCBudWxsIHwgdW5kZWZpbmVkPigocmVzb2x2ZSwgcmVqZWN0KSA9PiB7XHJcbiAgICAgIHRyeSB7XHJcblxyXG4gICAgICAgIGNvbnN0IHByZWZpeCA9IHR5cGVvZiBwcmVmaXhPclNlcmlhbGl6ZXIgPT09ICdzdHJpbmcnID8gcHJlZml4T3JTZXJpYWxpemVyIDogdW5kZWZpbmVkO1xyXG4gICAgICAgIHNlcmlhbGl6ZXIgPSBpc1NlcmlhbGl6ZXIocHJlZml4T3JTZXJpYWxpemVyKVxyXG4gICAgICAgICAgPyAocHJlZml4T3JTZXJpYWxpemVyIGFzIFN0b3JhZ2VTZXJpYWxpemVyKVxyXG4gICAgICAgICAgOiAhIXNlcmlhbGl6ZXJcclxuICAgICAgICAgICAgPyBzZXJpYWxpemVyXHJcbiAgICAgICAgICAgIDogdGhpcy5kZWZhdWx0U2VyaWFsaXplcjtcclxuXHJcbiAgICAgICAgcmVzb2x2ZShzZXJpYWxpemVyLmRlc2VyaWFsaXplKHRoaXMuc3RvcmFnZS5nZXRJdGVtKGNvbnN0cnVjdEtleShrZXksIHByZWZpeCwgdGhpcy5jb25maWd1cmF0aW9uLnByZWZpeCwgdGhpcy5jb25maWd1cmF0aW9uLmRlbGltaXRlcikpKSk7XHJcbiAgICAgIH0gY2F0Y2ggKGVycm9yKSB7XHJcbiAgICAgICAgcmVqZWN0KGVycm9yKTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBSZW1vdmVzIHRoZSBlbnRyeSBzcGVjaWZpZWQgYnkgdGhlIGdpdmVuIGtleS5cclxuICAgKiBAcGFyYW0ga2V5ICAgICBLZXkgaWRlbnRpZnlpbmcgdGhlIGVudHJ5IHRvIHJlbW92ZS5cclxuICAgKiBAcGFyYW0gcHJlZml4ICBPcHRpb25hbCBwcmVmaXggdG8gb3ZlcndyaXRlIHRoZSBjb25maWd1cmVkIG9uZS5cclxuICAgKi9cclxuICBwdWJsaWMgcmVtb3ZlKGtleTogc3RyaW5nLCBwcmVmaXg/OiBzdHJpbmcpOiBQcm9taXNlPGJvb2xlYW4+IHtcclxuICAgIHJldHVybiBuZXcgUHJvbWlzZSgocmVzb2x2ZSwgcmVqZWN0KSA9PiB7XHJcbiAgICAgIHRyeSB7XHJcbiAgICAgICAgdGhpcy5zdG9yYWdlLnJlbW92ZUl0ZW0oY29uc3RydWN0S2V5KGtleSwgcHJlZml4LCB0aGlzLmNvbmZpZ3VyYXRpb24ucHJlZml4LCB0aGlzLmNvbmZpZ3VyYXRpb24uZGVsaW1pdGVyKSk7XHJcbiAgICAgICAgcmVzb2x2ZSh0cnVlKTtcclxuICAgICAgfSBjYXRjaCAoZXJyb3IpIHtcclxuICAgICAgICByZWplY3QoZXJyb3IpO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIENsZWFycyBhbGwgZW50cmllcyBvZiB0aGUgYXBwbGljYXRpb25zIGxvY2FsIHN0b3JhZ2UuXHJcbiAgICovXHJcbiAgcHVibGljIGNsZWFyKCk6IFByb21pc2U8Ym9vbGVhbj4ge1xyXG4gICAgcmV0dXJuIG5ldyBQcm9taXNlKChyZXNvbHZlLCByZWplY3QpID0+IHtcclxuICAgICAgdHJ5IHtcclxuICAgICAgICB0aGlzLnN0b3JhZ2UuY2xlYXIoKTtcclxuICAgICAgICByZXNvbHZlKHRydWUpO1xyXG4gICAgICB9IGNhdGNoIChlcnJvcikge1xyXG4gICAgICAgIHJlamVjdChlcnJvcik7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxufVxyXG4iXX0=