import { DecoratorOpts } from '../models/localstorage/decorator-options';
/**
 * Provides a decoarator to bind a property directly to a storage value.
 * @param options configuration used for the decoarator
 */
export declare function DxcLocalStorage(options?: DecoratorOpts): (target: Object, propertyDescription: string) => void;
