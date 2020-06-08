import { MessageService } from './services/toaster/message.service';
import { NgModule, ModuleWithProviders, Input } from '@angular/core';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { HttpcallService } from './services/httpconfiguration/httpcall.service';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { InterceptorService } from './services/httpconfiguration/interceptor.service';
import { LoaderService } from './services/spinner/loader.service';
import { ConfigurationsetupService } from './services/startup/configurationsetup.service';

@NgModule({
  declarations: [
  ],
  imports: [
    CommonModule,
    BrowserAnimationsModule,
    FormsModule,
    ReactiveFormsModule,
    HttpClientModule
  ],
  providers: [HttpcallService,
    InterceptorService,
    {
      provide: HTTP_INTERCEPTORS,
      useClass: InterceptorService,
      multi: true,
    }],
  exports: [HttpClientModule]
})
export class AssureclaimsCommonModule {
  static forRoot(): ModuleWithProviders {
    return {
      ngModule: AssureclaimsCommonModule,
      providers: [HttpcallService, LoaderService, MessageService,
        ConfigurationsetupService, InterceptorService]
    };
  }
}
