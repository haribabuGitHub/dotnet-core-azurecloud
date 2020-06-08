import { ThemeService } from 'dxc-ngx-cdk';
import { AppRoutingModule } from './app-routing.module';
import { NgModule, ModuleWithProviders } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule, MatSlideToggleModule, MatIconModule, MatButtonModule } from '@angular/material';
import { GridModule, LookupModule, AssurespinnerModule } from 'assureclaims-common';
import { MainComponent } from './components/main/main.component';
import { FooterComponent } from './components/footer/footer.component';
import { HeaderComponent } from './components/header/header.component';
import { SidenavComponent } from './components/sidenav/sidenav.component';

@NgModule({
  declarations: [HeaderComponent, FooterComponent, SidenavComponent, MainComponent],
  imports: [
    CommonModule,
    MatSidenavModule,
    MatToolbarModule,
    MatIconModule,
    MatButtonModule,
    MatSlideToggleModule,
    AppRoutingModule,
    AssurespinnerModule,
    GridModule.forRoot(), LookupModule.forRoot(),
  ],
  providers: [{ provide: 'ThemeService', useClass: ThemeService }],
  exports: [MainComponent]
})
export class CoreModule {
  static forRoot(): ModuleWithProviders {
    return {
      ngModule: CoreModule
    };
  }
}
