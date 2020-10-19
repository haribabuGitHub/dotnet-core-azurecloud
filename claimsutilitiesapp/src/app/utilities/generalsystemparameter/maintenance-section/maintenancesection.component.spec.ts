import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { MaintenancesectionComponent } from './maintenancesection.component';

describe('MaintenancesectionComponent', () => {
  let component: MaintenancesectionComponent;
  let fixture: ComponentFixture<MaintenancesectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ MaintenancesectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(MaintenancesectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
