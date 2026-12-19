import React from 'react';
import PageContent from './PageContent';
import PageContentBody from './PageContentBody';

// A page of the new UI that is not there yet: the old UI still has it
function PlaceholderPage({ title }: { title: string }) {
  return (
    <PageContent title={title}>
      <PageContentBody>
        <p>
          {title} is not in the new interface yet. The old one has it:{' '}
          <a href="/">open the old interface</a>.
        </p>
      </PageContentBody>
    </PageContent>
  );
}

export default PlaceholderPage;
