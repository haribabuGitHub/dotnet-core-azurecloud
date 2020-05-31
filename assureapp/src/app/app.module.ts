import { AppInitializer } from './app-initializer.service';
import { CoreModule } from './core/core.module';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { NgModule, APP_INITIALIZER } from '@angular/core';
import { AppComponent } from './app.component';

import { AssureclaimsCommonModule, InterceptorService, HttpcallService } from 'assureclaims-common';
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
export function startupServiceFactory(startupService: AppInitializer) {
  return (): Promise<any> => {
    return startupService.loadConfig();
  };
}

@NgModule({
  declarations: [
    AppComponent
  ],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    HttpClientModule,
    AssureclaimsCommonModule,
    CoreModule.forRoot()
  ],
  providers: [AppInitializer,
    {
      provide: APP_INITIALIZER,
      useFactory: startupServiceFactory,
      deps: [AppInitializer],
      multi: true

    },
    ],
  bootstrap: [AppComponent]
})
export class AppModule { }
