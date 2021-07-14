import { StorageSerializer } from '../../models/localstorage/storage-serializer';
/**
 * Provides a default serialization mechanism while
 */
export declare class DefaultSerializer implements StorageSerializer {
    /**
     * @inheritdoc
     */
    serialize(value: any): string;
    /**
     * @inheritdoc
     */
    deserialize(storedValue: string): any;
}
