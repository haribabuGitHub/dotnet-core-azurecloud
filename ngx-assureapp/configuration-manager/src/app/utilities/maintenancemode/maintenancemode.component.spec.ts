import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MaintenancemodeComponent } from './maintenancemode.component';

describe('MaintenancemodeComponent', () => {
  let component: MaintenancemodeComponent;
  let fixture: ComponentFixture<MaintenancemodeComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MaintenancemodeComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MaintenancemodeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
