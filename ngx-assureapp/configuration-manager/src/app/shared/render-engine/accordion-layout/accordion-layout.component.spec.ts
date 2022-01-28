import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AccordionLayoutComponent } from './accordion-layout.component';

describe('AccordionLayoutComponent', () => {
  let component: AccordionLayoutComponent;
  let fixture: ComponentFixture<AccordionLayoutComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ AccordionLayoutComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(AccordionLayoutComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
