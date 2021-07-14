import { NgModule } from '@angular/core';
import { DxcLocalStorageDirective } from '../directives/localstorage/dxc-localstorage.directive';
import { DXC_LOCAL_STORAGE_CONFIG } from '../helpers/localstorage/storage-config';
import { DefaultSerializer } from '../helpers/localstorage/default-serializer';
import { DXC_LOCAL_STORAGE_SERIALIZER } from '../helpers/localstorage/storage-serializer';
/**
 * Provides the librarys module.
 */
export class DxcLocalStorageModule {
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
    static forRoot(config) {
        return {
            ngModule: DxcLocalStorageModule,
            providers: [
                {
                    provide: DXC_LOCAL_STORAGE_CONFIG,
                    useValue: config
                }
            ]
        };
    }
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
    static forChild() {
        return { ngModule: DxcLocalStorageModule };
    }
}
DxcLocalStorageModule.decorators = [
    { type: NgModule, args: [{
                imports: [],
                declarations: [
                    DxcLocalStorageDirective
                ],
                exports: [
                    DxcLocalStorageDirective
                ],
                providers: [
                    {
                        provide: DXC_LOCAL_STORAGE_SERIALIZER,
                        useClass: DefaultSerializer
                    }
                ]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxvY2Fsc3RvcmFnZS5tb2R1bGUuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1sb2NhbHN0b3JhZ2UvZHhjLWxvY2Fsc3RvcmFnZS5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUF1QixRQUFRLEVBQXNCLE1BQU0sZUFBZSxDQUFDO0FBR2xGLE9BQU8sRUFBRSx3QkFBd0IsRUFBRSxNQUFNLHVEQUF1RCxDQUFDO0FBQ2pHLE9BQU8sRUFBRSx3QkFBd0IsRUFBRSxNQUFNLHdDQUF3QyxDQUFDO0FBQ2xGLE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLDRDQUE0QyxDQUFDO0FBQy9FLE9BQU8sRUFBRSw0QkFBNEIsRUFBRSxNQUFNLDRDQUE0QyxDQUFDO0FBRTFGOztHQUVHO0FBaUJILE1BQU0sT0FBTyxxQkFBcUI7SUFFaEM7Ozs7Ozs7Ozs7Ozs7OztPQWVHO0lBQ0ksTUFBTSxDQUFDLE9BQU8sQ0FBQyxNQUFxQztRQUN6RCxPQUFPO1lBQ0wsUUFBUSxFQUFFLHFCQUFxQjtZQUMvQixTQUFTLEVBQUU7Z0JBQ1Q7b0JBQ0UsT0FBTyxFQUFFLHdCQUF3QjtvQkFDakMsUUFBUSxFQUFFLE1BQU07aUJBQ2pCO2FBQ0Y7U0FDRixDQUFDO0lBQ0osQ0FBQztJQUVEOzs7Ozs7Ozs7Ozs7O09BYUc7SUFDSSxNQUFNLENBQUMsUUFBUTtRQUNwQixPQUFPLEVBQUUsUUFBUSxFQUFFLHFCQUFxQixFQUFFLENBQUE7SUFDNUMsQ0FBQzs7O1lBOURGLFFBQVEsU0FBQztnQkFDUixPQUFPLEVBQUUsRUFDUjtnQkFDRCxZQUFZLEVBQUU7b0JBQ1osd0JBQXdCO2lCQUN6QjtnQkFDRCxPQUFPLEVBQUU7b0JBQ1Asd0JBQXdCO2lCQUN6QjtnQkFDRCxTQUFTLEVBQUU7b0JBQ1Q7d0JBQ0UsT0FBTyxFQUFFLDRCQUE0Qjt3QkFDckMsUUFBUSxFQUFFLGlCQUFpQjtxQkFDNUI7aUJBQ0Y7YUFDRiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE1vZHVsZVdpdGhQcm92aWRlcnMsIE5nTW9kdWxlLCBPcHRpb25hbCwgU2tpcFNlbGYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbmltcG9ydCB7IER4Y0xvY2Fsc3RvcmFnZUNvbmZpZ3VyYXRpb24gfSBmcm9tICcuLi9tb2RlbHMvbG9jYWxzdG9yYWdlL3N0b3JhZ2UtY29uZmlndXJhdGlvbic7XHJcbmltcG9ydCB7IER4Y0xvY2FsU3RvcmFnZURpcmVjdGl2ZSB9IGZyb20gJy4uL2RpcmVjdGl2ZXMvbG9jYWxzdG9yYWdlL2R4Yy1sb2NhbHN0b3JhZ2UuZGlyZWN0aXZlJztcclxuaW1wb3J0IHsgRFhDX0xPQ0FMX1NUT1JBR0VfQ09ORklHIH0gZnJvbSAnLi4vaGVscGVycy9sb2NhbHN0b3JhZ2Uvc3RvcmFnZS1jb25maWcnO1xyXG5pbXBvcnQgeyBEZWZhdWx0U2VyaWFsaXplciB9IGZyb20gJy4uL2hlbHBlcnMvbG9jYWxzdG9yYWdlL2RlZmF1bHQtc2VyaWFsaXplcic7XHJcbmltcG9ydCB7IERYQ19MT0NBTF9TVE9SQUdFX1NFUklBTElaRVIgfSBmcm9tICcuLi9oZWxwZXJzL2xvY2Fsc3RvcmFnZS9zdG9yYWdlLXNlcmlhbGl6ZXInO1xyXG5cclxuLyoqXHJcbiAqIFByb3ZpZGVzIHRoZSBsaWJyYXJ5cyBtb2R1bGUuXHJcbiAqL1xyXG5ATmdNb2R1bGUoe1xyXG4gIGltcG9ydHM6IFtcclxuICBdLFxyXG4gIGRlY2xhcmF0aW9uczogW1xyXG4gICAgRHhjTG9jYWxTdG9yYWdlRGlyZWN0aXZlXHJcbiAgXSxcclxuICBleHBvcnRzOiBbXHJcbiAgICBEeGNMb2NhbFN0b3JhZ2VEaXJlY3RpdmVcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW1xyXG4gICAge1xyXG4gICAgICBwcm92aWRlOiBEWENfTE9DQUxfU1RPUkFHRV9TRVJJQUxJWkVSLFxyXG4gICAgICB1c2VDbGFzczogRGVmYXVsdFNlcmlhbGl6ZXJcclxuICAgIH1cclxuICBdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNMb2NhbFN0b3JhZ2VNb2R1bGUge1xyXG5cclxuICAvKipcclxuICAgKiBDcmVhdGVzIGFuZCBjb25maWd1cmVzIGEgbW9kdWxlIHdpdGggYWxsIHRoZSBwcm92aWRlcnMgYW5kIGRpcmVjdGl2ZXMuXHJcbiAgICpcclxuICAgKiBXaGVuIHJlZ2lzdGVyaW5nIHRoZSBOZ01vZHVsZSBhdCB0aGUgcm9vdCwgaW1wb3J0IGFzIGZvbGxvd3M6XHJcbiAgICpcclxuICAgKiBgYGBcclxuICAgKiBATmdNb2R1bGUoe1xyXG4gICAqICAgaW1wb3J0czogW0R4Y0xvY2FsU3RvcmFnZU1vZHVsZS5mb3JSb290KGNvbmZpZyldXHJcbiAgICogfSlcclxuICAgKiBjbGFzcyBNeU5nTW9kdWxlIHt9XHJcbiAgICogYGBgXHJcbiAgICpcclxuICAgKiBAcGFyYW0gY29uZmlnIEFuIGBEeGNMb2NhbHN0b3JhZ2VDb25maWd1cmF0aW9uYCBjb25maWd1cmF0aW9uIG9iamVjdCB0aGF0IGNvbnRyb2xzIGhvdyBhY2Nlc3NpbmcgbG9jYWxzdG9yYWdlIGlzIHBlcmZvcm1lZC5cclxuICAgKiBAcmV0dXJuIFRoZSBuZXcgYE5nTW9kdWxlYC5cclxuICAgKlxyXG4gICAqL1xyXG4gIHB1YmxpYyBzdGF0aWMgZm9yUm9vdChjb25maWc/OiBEeGNMb2NhbHN0b3JhZ2VDb25maWd1cmF0aW9uKTogTW9kdWxlV2l0aFByb3ZpZGVyczxEeGNMb2NhbFN0b3JhZ2VNb2R1bGU+IHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBEeGNMb2NhbFN0b3JhZ2VNb2R1bGUsXHJcbiAgICAgIHByb3ZpZGVyczogW1xyXG4gICAgICAgIHtcclxuICAgICAgICAgIHByb3ZpZGU6IERYQ19MT0NBTF9TVE9SQUdFX0NPTkZJRyxcclxuICAgICAgICAgIHVzZVZhbHVlOiBjb25maWdcclxuICAgICAgICB9XHJcbiAgICAgIF1cclxuICAgIH07XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBDcmVhdGVzIGFuZCBjb25maWd1cmVzIGEgbW9kdWxlIHdpdGggYWxsIHRoZSBwcm92aWRlcnMgYW5kIGRpcmVjdGl2ZXMuXHJcbiAgICogV2hlbiByZWdpc3RlcmluZyBmb3Igc3VibW9kdWxlcyBhbmQgbGF6eS1sb2FkZWQgc3VibW9kdWxlcywgY3JlYXRlIHRoZSBOZ01vZHVsZSBhcyBmb2xsb3dzOlxyXG4gICAqXHJcbiAgICogYGBgXHJcbiAgICogQE5nTW9kdWxlKHtcclxuICAgKiAgIGltcG9ydHM6IFtEeGNMb2NhbFN0b3JhZ2VNb2R1bGUuZm9yQ2hpbGQoKV1cclxuICAgKiB9KVxyXG4gICAqIGNsYXNzIE15TmdNb2R1bGUge31cclxuICAgKiBgYGBcclxuICAgKlxyXG4gICAqIEByZXR1cm4gVGhlIG5ldyBOZ01vZHVsZS5cclxuICAgKlxyXG4gICAqL1xyXG4gIHB1YmxpYyBzdGF0aWMgZm9yQ2hpbGQoKTogTW9kdWxlV2l0aFByb3ZpZGVyczxEeGNMb2NhbFN0b3JhZ2VNb2R1bGU+IHtcclxuICAgIHJldHVybiB7IG5nTW9kdWxlOiBEeGNMb2NhbFN0b3JhZ2VNb2R1bGUgfVxyXG4gIH1cclxufVxyXG4iXX0=