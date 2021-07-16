import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { OrphanReserveSectionComponent } from './orphan-reserve-section.component';

describe('OrphanReserveSectionComponent', () => {
  let component: OrphanReserveSectionComponent;
  let fixture: ComponentFixture<OrphanReserveSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ OrphanReserveSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(OrphanReserveSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
