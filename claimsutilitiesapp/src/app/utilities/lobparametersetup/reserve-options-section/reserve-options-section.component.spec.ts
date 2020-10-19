import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReserveOptionsSectionComponent } from './reserve-options-section.component';

describe('ReserveOptionsSectionComponent', () => {
  let component: ReserveOptionsSectionComponent;
  let fixture: ComponentFixture<ReserveOptionsSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReserveOptionsSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReserveOptionsSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
