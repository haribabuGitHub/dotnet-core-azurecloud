import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReserveBalanceOptionSectionComponent } from './reserve-balance-option-section.component';

describe('ReserveBalanceOptionSectionComponent', () => {
  let component: ReserveBalanceOptionSectionComponent;
  let fixture: ComponentFixture<ReserveBalanceOptionSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReserveBalanceOptionSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReserveBalanceOptionSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
