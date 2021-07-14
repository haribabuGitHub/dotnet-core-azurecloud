import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { TimeAndExpenseModuleComponent } from './time-and-expense-module.component';

describe('TimeAndExpenseModuleComponent', () => {
  let component: TimeAndExpenseModuleComponent;
  let fixture: ComponentFixture<TimeAndExpenseModuleComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ TimeAndExpenseModuleComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(TimeAndExpenseModuleComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
