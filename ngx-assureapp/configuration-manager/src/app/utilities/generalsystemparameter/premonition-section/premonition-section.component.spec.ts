import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PremonitionSectionComponent } from './premonition-section.component';

describe('PremonitionSectionComponent', () => {
  let component: PremonitionSectionComponent;
  let fixture: ComponentFixture<PremonitionSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PremonitionSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PremonitionSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
