import { SearchPipe } from './pipes/search.pipe';
import { AppNumberValidateDirective } from './validators/validation';
import { ThemeService } from 'dxc-ngx-cdk';
// import {  } from "";
import { AppRoutingModule } from './app-routing.module';
import { NgModule, ModuleWithProviders, SkipSelf, Optional } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule, MatSlideToggleModule, MatIconModule, MatButtonModule, MatCardModule, MatDialogModule, MatMenuModule, MatTabsModule } from '@angular/material';
import { GridModule, LookupModule, AssurespinnerModule, ConfirmationDialogModule } from 'assureclaims-common';
import { MainComponent } from './components/main/main.component';
import { FooterComponent } from './components/footer/footer.component';
import { HeaderComponent } from './components/header/header.component';
import { SidenavComponent } from './components/sidenav/sidenav.component';
import { ResourceRequestService } from '../core/services/service-request.service';
import { RouteNavigationService } from './services/route-navigation.service';
import { NavigationBarComponent } from './components/navigation-bar/navigation-bar.component';
import { SizeDetectorComponent } from './components/size-detector/size-detector.component';
import { ResizeService } from './services/size-detector.service';
@NgModule({
  declarations: [HeaderComponent, FooterComponent,
    SidenavComponent, MainComponent, AppNumberValidateDirective,
    NavigationBarComponent, SizeDetectorComponent, SearchPipe],
  imports: [
    CommonModule,
    MatDialogModule,
    MatMenuModule,
    MatTabsModule,
    MatSidenavModule,
    MatToolbarModule,
    MatIconModule,
    MatButtonModule,
    MatCardModule,
    MatSlideToggleModule,
    AppRoutingModule,
    AssurespinnerModule,
    GridModule.forRoot(), LookupModule.forRoot(), ConfirmationDialogModule
  ],
  providers: [{ provide: 'ThemeService', useClass: ThemeService }, ResizeService],
  exports: [MainComponent]
})
export class CoreModule {
  constructor(@Optional() @SkipSelf() parentModule: CoreModule) {
    if (parentModule) {
      throw new Error(
        'CoreModule is already loaded. Import it in the AppModule only');
    }
  }
  static forRoot(): ModuleWithProviders {
    return {
      ngModule: CoreModule,
      providers: [ResourceRequestService, RouteNavigationService, ResizeService]
    };
  }
}
