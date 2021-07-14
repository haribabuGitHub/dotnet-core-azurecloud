import { ModuleWithProviders } from '@angular/core';
import { DxcLocalstorageConfiguration } from '../models/localstorage/storage-configuration';
/**
 * Provides the librarys module.
 */
export declare class DxcLocalStorageModule {
    /**
     * Creates and configures a module with all the providers and directives.
     *
     * When registering the NgModule at the root, import as follows:
     *
     * ```
     * @NgModule({
     *   imports: [DxcLocalStorageModule.forRoot(config)]
     * })
     * class MyNgModule {}
     * ```
     *
     * @param config An `DxcLocalstorageConfiguration` configuration object that controls how accessing localstorage is performed.
     * @return The new `NgModule`.
     *
     */
    static forRoot(config?: DxcLocalstorageConfiguration): ModuleWithProviders<DxcLocalStorageModule>;
    /**
     * Creates and configures a module with all the providers and directives.
     * When registering for submodules and lazy-loaded submodules, create the NgModule as follows:
     *
     * ```
     * @NgModule({
     *   imports: [DxcLocalStorageModule.forChild()]
     * })
     * class MyNgModule {}
     * ```
     *
     * @return The new NgModule.
     *
     */
    static forChild(): ModuleWithProviders<DxcLocalStorageModule>;
}
