import { DxcLocalstorageConfiguration } from '../../models/localstorage/storage-configuration';
import { PromisableService } from './promisable.service';
import { StorageSerializer } from '../../models/localstorage/storage-serializer';
/**
 * Provides a service to access the localstorage.
 */
export declare class LocalStorageService {
    private readonly defaultSerializer;
    readonly config?: DxcLocalstorageConfiguration;
    private readonly promisable;
    private readonly storage;
    /**
     * Creates a new instance.
     */
    constructor(defaultSerializer: StorageSerializer, config?: DxcLocalstorageConfiguration);
    /**
     * Returns a service variant based on Promises.
     */
    asPromisable(): PromisableService;
    /**
     * Gets the number of entries in the applications local storage.
     */
    count(): number | undefined;
    /**
     * Returns the nth (defined by the index parameter) key in the storage.
     * The order of keys is user-agent defined, so you should not rely on it.
     * @param index   An integer representing the number of the key you want to get the name of. This is a zero-based index.
     */
    getKey(index: number): string | null | undefined;
    /**
     * Adds the value with the given key or updates an existing entry.
     * @param key     Key to store.
     * @param value   Value to store.
     * @param prefixOrSerializer  Optional prefix or serializer to overwrite the configured one.
     */
    set(key: string, value: any, prefixOrSerializer?: string | StorageSerializer): void;
    /**
     * Adds the value with the given key or updates an existing entry.
     * @param key     Key to store.
     * @param value   Value to store.
     * @param prefixOrSerializer  prefix or serializer to overwrite the configured one.
     */
    set(key: string, value: any, prefixOrSerializer: string | StorageSerializer): void;
    /**
     * Adds the value with the given key or updates an existing entry.
     * @param key     Key to store.
     * @param value   Value to store.
     * @param prefix  Optional prefix to overwrite the configured one.
     * @param serializer  Optional serilizer.
     */
    set(key: string, value: any, prefix: string, serializer: StorageSerializer): void;
    /**
     * Gets the entry specified by the given key or null.
     * @param key     Key identifying the wanted entry.
     * @param prefixOrSerializer  Optional prefix or serializer to overwrite the configured one.
     * @param serializer  Optional serilizer.
     */
    get(key: string, prefixOrSerializer?: string | StorageSerializer): any | null | undefined;
    /**
     * Gets the entry specified by the given key or null.
     * @param key     Key identifying the wanted entry.
     * @param prefixOrSerializer  prefix or serializer to overwrite the configured one.
     */
    get(key: string, prefixOrSerializer: string | StorageSerializer): any | null | undefined;
    /**
     * Gets the entry specified by the given key or null.
     * @param key     Key identifying the wanted entry.
     * @param prefix  prefix or serializer to overwrite the configured one.
     * @param serializer serilizer.
     */
    get(key: string, prefix: string, serializer: StorageSerializer): any | null | undefined;
    /**
     * Removes the entry specified by the given key.
     * @param key     Key identifying the entry to remove.
     * @param prefix  Optional prefix to overwrite the configured one.
     */
    remove(key: string, prefix?: string): void;
    /**
     * Clears all entries of the applications local storage.
     */
    clear(): void;
}
