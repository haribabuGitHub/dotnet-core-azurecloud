import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PrefixsuffixSectionComponent } from './prefixsuffix-section.component';

describe('PrefixsuffixSectionComponent', () => {
  let component: PrefixsuffixSectionComponent;
  let fixture: ComponentFixture<PrefixsuffixSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PrefixsuffixSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PrefixsuffixSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
